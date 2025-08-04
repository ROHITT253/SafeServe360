namespace SafeServe360.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = null;
        public string Email { get; set; } = null;
        public string PasswordHash { get; set; } = null;
        public string RoleId { get; set; } = null;
        public bool IsApproved { get; set; }
        public Role Role { get; set; } = null!;
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }

    }
}
