using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeServe360.Data;
using SafeServe360.Models;
using SafeServe360.Helpers;
using SafeServe360.DTOs;

namespace SafeServe360.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenHelper _jwtHelper; 

 
        public AuthController(ApplicationDbContext context, JwtTokenHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            // Validate Role
            var validRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == dto.RoleId);
            if (validRole == null)
                return BadRequest("Invalid role selected. Please choose a valid role.");

            // Check if email already exists (optional but recommended)
            var existingUser = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (existingUser)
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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password");

            if (!user.IsApproved)
                return Forbid("User not yet approved by admin");

            var token = _jwtHelper.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                Role = user.RoleId

            });
        }
    }
}
