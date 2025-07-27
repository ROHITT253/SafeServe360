using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult AdminDashboard()
        {
            return Ok("Welcome to the Admin Dashboard");
        }

        [Authorize(Roles = "QA Manager")]
        [HttpGet("qa")]
        public IActionResult QAManagerDashboard()
        {
            return Ok("Welcome to the QA Manager Dashboard");
        }

        [Authorize(Roles = "Kitchen Staff")]
        [HttpGet("kitchen")]
        public IActionResult KitchenStaffDashboard()
        {
            return Ok("Welcome to the Kitchen Staff Dashboard");
        }

        [Authorize(Roles = "Supplier")]
        [HttpGet("supplier")]
        public IActionResult SupplierDashboard()
        {
            return Ok("Welcome to the Supplier Dashboard");
        }

        [Authorize(Roles = "Auditor")]
        [HttpGet("auditor")]
        public IActionResult AuditorDashboard()
        {
            return Ok("Welcome to the Auditor Dashboard");
        }
    }
}
