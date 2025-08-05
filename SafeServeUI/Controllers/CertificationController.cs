using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SafeServeUI.Controllers
{
    public class CertificationController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CertificationController(IHttpClientFactory clientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _clientFactory = clientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Upload() => View();

        [HttpPost]
        public async Task<IActionResult> Upload(string CertificationName, DateTime IssueDate, DateTime ExpiryDate)
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWT");
            var userId = _httpContextAccessor.HttpContext.Session.GetString("UserId"); // ✅ Store UserId in session during login

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Auth");

            var client = _clientFactory.CreateClient("SafeServe360API");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var payload = new
            {
                CertificationName,
                IssueDate,
                ExpiryDate,
                UserId = int.Parse(userId)
            };

            var response = await client.PostAsJsonAsync("certification/add", payload);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Certification uploaded successfully!";
                return RedirectToAction("Upload");
            }

            ViewBag.Error = "Failed to upload certification. Please try again.";
            return View();
        }
    }
}

