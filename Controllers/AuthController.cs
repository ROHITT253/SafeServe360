using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeServe360.Data;
using SafeServe360.Models;
using SafeServe360.Helpers;
using SafeServe360.DTOs;
using System.Net;
using System.Net.Mail;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenHelper _jwtHelper;
        private readonly IConfiguration _configuration;  // ✅ To read SmtpSettings from appsettings.json
        private static Dictionary<string, (string Otp, DateTime Expiry)> OtpStore = new(); // OTP with expiry

        public AuthController(ApplicationDbContext context, JwtTokenHelper jwtHelper, IConfiguration configuration)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _configuration = configuration;
        }

        // ✅ Registration API
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var validRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == dto.RoleId);
            if (validRole == null)
                return BadRequest("Invalid role selected. Please choose a valid role.");

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already registered.");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = dto.RoleId,
                IsApproved = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok("Registration successful. Awaiting approval.");
        }

        // ✅ Login Step 1: Validate credentials & send OTP
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password.");

            if (!user.IsApproved)
                return Forbid("User not yet approved by admin.");

            // ✅ Generate OTP and set expiry (5 minutes)
            var otp = new Random().Next(100000, 999999).ToString();
            OtpStore[user.Email] = (otp, DateTime.UtcNow.AddMinutes(5));

            await SendOtpEmail(user.Email, otp);
            return Ok("OTP sent to your email. Please verify within 5 minutes.");
        }

        // ✅ Login Step 2: Verify OTP & Issue JWT
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto dto)
        {
            if (!OtpStore.ContainsKey(dto.Email))
                return Unauthorized("OTP not found. Please request a new OTP.");

            var (storedOtp, expiry) = OtpStore[dto.Email];

            if (DateTime.UtcNow > expiry)
            {
                OtpStore.Remove(dto.Email);
                return Unauthorized("OTP expired. Please login again.");
            }

            if (storedOtp != dto.Otp)
                return Unauthorized("Invalid OTP.");

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return Unauthorized("User not found.");

            OtpStore.Remove(dto.Email); // Remove OTP after successful verification

            var token = _jwtHelper.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.RoleId
            });
        }

        // ✅ Helper: Send OTP Email (Read SMTP from appsettings.json)
        private async Task SendOtpEmail(string email, string otp)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");

            using var smtp = new SmtpClient(smtpSettings["Host"], int.Parse(smtpSettings["Port"]))
            {
                Credentials = new NetworkCredential(smtpSettings["User"], smtpSettings["Password"]),
                EnableSsl = bool.Parse(smtpSettings["EnableSSL"])
            };

            var mail = new MailMessage
            {
                From = new MailAddress(smtpSettings["User"], "SafeServe360"),
                Subject = "Your SafeServe360 OTP Code",
                Body = $"Your OTP code is: {otp}\n\nThis code will expire in 5 minutes.",
                IsBodyHtml = false
            };

            mail.To.Add(email);
            await smtp.SendMailAsync(mail);
        }
    }
}
