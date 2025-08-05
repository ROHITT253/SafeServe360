namespace SafeServeUI.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; }   // JWT Token
        public string Email { get; set; }   // User Email
        public string Role { get; set; }    // Role ID (e.g., ADMIN, QA, KITCH, SUP, AUD)
    }
}
