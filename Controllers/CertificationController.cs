using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeServe360.Data;
using SafeServe360.DTOs;
using SafeServe360.Models;
using System.Security.Claims;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CertificationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CertificationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ POST: Admin assigns certification to any user
        [HttpPost("assign")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> AssignCertification([FromBody] CertificationDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                return NotFound("User not found.");

            // Auto-fill IssuedBy (Admin's name from JWT)
            string issuedBy = dto.IssuedBy ?? User.FindFirstValue(ClaimTypes.Name) ?? "System Admin";

            var cert = new Certification
            {
                CertificationName = dto.CertificationName,
                IssueDate = dto.IssueDate,
                ExpiryDate = dto.ExpiryDate,
                IssuedBy = issuedBy,
                UserId = dto.UserId
            };

            _context.Certifications.Add(cert);
            await _context.SaveChangesAsync();

            return Ok("Certification assigned successfully.");
        }

        // ✅ POST: User uploads their own certification (self-upload)
        [HttpPost("upload")]
        [Authorize] // Any logged-in user
        public async Task<IActionResult> UploadOwnCertification([FromBody] CertificationDto dto)
        {
            // Get logged-in user's ID from JWT
            var loggedInUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cert = new Certification
            {
                CertificationName = dto.CertificationName,
                IssueDate = dto.IssueDate,
                ExpiryDate = dto.ExpiryDate,
                IssuedBy = dto.IssuedBy ?? "Self-Uploaded",
                UserId = loggedInUserId
            };

            _context.Certifications.Add(cert);
            await _context.SaveChangesAsync();

            return Ok("Certification uploaded successfully.");
        }

        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddCertification([FromBody] CertificationDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return NotFound("User not found.");

            var cert = new Certification
            {
                CertificationName = dto.CertificationName,
                IssueDate = dto.IssueDate,
                ExpiryDate = dto.ExpiryDate,
                UserId = dto.UserId,
                IssuedBy = "Admin" // or extract from JWT if required
            };

            _context.Certifications.Add(cert);
            await _context.SaveChangesAsync();

            return Ok("Certification uploaded successfully.");
        }


        //  GET: View certifications for a specific user
        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserCertifications(int userId)
        {
            var certs = await _context.Certifications
                                      .Where(c => c.UserId == userId)
                                      .ToListAsync();
            return Ok(certs);
        }

        // ✅ GET: Certifications expiring in 30 days (Admin + QA only)
        [HttpGet("expiring")]
        [Authorize(Roles = "ADMIN,QA")]
        public async Task<IActionResult> GetExpiringCertifications()
        {
            var today = DateTime.Now;
            var certs = await _context.Certifications
                                      .Where(c => c.ExpiryDate <= today.AddDays(30))
                                      .ToListAsync();
            return Ok(certs);
        }
    }
}
