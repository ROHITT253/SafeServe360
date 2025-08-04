using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeServe360.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ 1. Certifications Expiring Soon (For Admin & Auditor)
        [HttpGet("certifications-expiring")]
        [Authorize(Roles = "ADMIN,AUD")]
        public async Task<IActionResult> GetExpiringCertifications()
        {
            var today = DateTime.UtcNow;
            var expiringCerts = await _context.Certifications
                .Include(c => c.User)
                .Where(c => c.ExpiryDate <= today.AddDays(30))
                .Select(c => new
                {
                    c.CertificationName,
                    UserName = c.User.Name,
                    c.ExpiryDate
                })
                .ToListAsync();

            return Ok(expiringCerts);
        }

        // ✅ 2. User Approval Logs (For Admin)
        [HttpGet("user-approvals-log")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetUserApprovalsLog()
        {
            var approvedUsers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.IsApproved)
                .OrderByDescending(u => u.UserId)
                .Select(u => new
                {
                    u.Name,
                    u.Email,
                    Role = u.Role.RoleName,
                    u.IsApproved
                })
                .ToListAsync();

            return Ok(approvedUsers);
        }
    }
}
