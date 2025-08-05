using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SafeServeUI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DashboardController(IHttpClientFactory clientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _clientFactory = clientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private async Task<IActionResult> EnsureAuthenticated()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Auth");
            return null!;
        }
        [Route("Dashboard/Admin")]
        public async Task<IActionResult> Admin()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWT");
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Auth");

            var client = _clientFactory.CreateClient("SafeServe360API");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // ✅ Fetch admin data
            var adminResponse = await client.GetAsync("dashboard/admin");
            ViewBag.AdminData = adminResponse.IsSuccessStatusCode
                ? await adminResponse.Content.ReadAsStringAsync()
                : "Welcome Admin!";

            // ✅ Fetch pending users
            var pendingResponse = await client.GetAsync("auth/pending-users");
            ViewBag.PendingUsers = pendingResponse.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<List<dynamic>>(await pendingResponse.Content.ReadAsStringAsync())
                : new List<dynamic>();

            return View();
        }

        [HttpPost]
        [Route("Dashboard/ApproveUser")]
        public async Task<IActionResult> ApproveUser(int userId)
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWT");
            var client = _clientFactory.CreateClient("SafeServe360API");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync($"auth/approve/{userId}", null);
            TempData[response.IsSuccessStatusCode ? "Success" : "Error"] =
                response.IsSuccessStatusCode ? "User approved successfully!" : "Failed to approve user.";

            return RedirectToAction("Admin");
        }


        // ✅ QA Manager Dashboard
        [Route("Dashboard/QA")]
        public async Task<IActionResult> QAManager()
        {
            var redirect = await EnsureAuthenticated();
            if (redirect != null) return redirect;

            var certs = await FetchApiData("certification/expiring");
            ViewBag.ExpiringCerts = JsonSerializer.Deserialize<List<dynamic>>(certs ?? "[]");
            return View("QAManager");
        }

        // ✅ Kitchen Staff Dashboard
        [Route("Dashboard/Kitchen")]
        public IActionResult Kitchen() => View();

        // ✅ Supplier Dashboard
        [Route("Dashboard/Supplier")]
        public IActionResult Supplier() => View();

        // ✅ Auditor Dashboard
        [Route("Dashboard/Auditor")]
        public IActionResult Auditor() => View();

        // 🔹 Helper Method to Call API
        private async Task<string?> FetchApiData(string endpoint)
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWT");
            var client = _clientFactory.CreateClient("SafeServe360API");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.GetAsync(endpoint);

            return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync() : null;
        }
    }
}
