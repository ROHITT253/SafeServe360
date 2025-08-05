using Microsoft.AspNetCore.Mvc;
using SafeServeUI.DTOs;
using System.Text.Json;

namespace SafeServeUI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ REGISTER (GET)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ✅ REGISTER (POST)
        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var client = _httpClientFactory.CreateClient("SafeServe360API");
            var response = await client.PostAsJsonAsync("auth/register", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "✅ Registration successful! Awaiting admin approval.";
                return RedirectToAction("Login");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = $"❌ Registration failed: {error}";
            return View(dto);
        }

        // ✅ LOGIN (Step 1: Enter Email + Password → OTP sent to email)
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var client = _httpClientFactory.CreateClient("SafeServe360API");
            var response = await client.PostAsJsonAsync("auth/login", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Email"] = dto.Email; // store email temporarily for OTP verification
                return RedirectToAction("VerifyOtp");
            }

            ViewBag.Error = "❌ Invalid email or password.";
            return View(dto);
        }

        // ✅ OTP Verification (Step 2)
        [HttpGet]
        public IActionResult VerifyOtp()
        {
            if (TempData["Email"] == null)
                return RedirectToAction("Login");

            return View(new OtpVerificationDto { Email = TempData["Email"].ToString()! });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(OtpVerificationDto dto)
        {
            var client = _httpClientFactory.CreateClient("SafeServe360API");
            var response = await client.PostAsJsonAsync("auth/verify-otp", dto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

                // ✅ Store JWT & User Info in Session
                HttpContext.Session.SetString("JWT", result.Token!);
                HttpContext.Session.SetString("UserRole", result.Role!);
                HttpContext.Session.SetString("UserName", result.Email!);

                // ✅ Redirect based on Role
                return result.Role switch
                {
                    "ADMIN" => RedirectToAction("Admin", "Dashboard"),
                    "QA" => RedirectToAction("QA", "Dashboard"),
                    "KITCH" => RedirectToAction("Kitchen", "Dashboard"),
                    "SUP" => RedirectToAction("Supplier", "Dashboard"),
                    "AUD" => RedirectToAction("Auditor", "Dashboard"),
                    _ => RedirectToAction("Index", "Home")
                };
            }

            ViewBag.Error = "❌ Invalid or expired OTP.";
            return View(dto);
        }

        // ✅ LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
