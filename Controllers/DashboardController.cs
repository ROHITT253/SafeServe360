using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        // Accessible only by Admins
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-dashboard")]
        public IActionResult AdminDashboard()
        {
            return Ok("Welcome Admin! You have access to the admin dashboard.");
        }

        // Accessible only by QA Manager
        [Authorize(Roles = "QA Manager")]
        [HttpGet("qa-tasks")]
        public IActionResult QATasks()
        {
            return Ok("Welcome QA Manager! Here are your QA tasks.");
        }

        // Accessible only by Kitchen Staff
        [Authorize(Roles = "Kitchen Staff")]
        [HttpGet("kitchen-dashboard")]
        public IActionResult KitchenDashboard()
        {
            return Ok("Welcome Kitchen Staff!");
        }

        // Accessible only by Supplier
        [Authorize(Roles = "Supplier")]
        [HttpGet("supplier-portal")]
        public IActionResult SupplierPortal()
        {
            return Ok("Welcome Supplier!");
        }

        [Authorize(Roles = "Auditor")]
        [HttpGet("audit-logs")]
        public IActionResult ViewAuditLogs()
        {
            return Ok("Audit logs accessed by Auditor");
        }
    }
}

