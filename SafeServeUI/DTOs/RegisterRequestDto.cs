namespace SafeServeUI.DTOs
{
    public class RegisterRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty; // Example: ADMIN, QA, KITCH, SUP, AUD
    }
}
