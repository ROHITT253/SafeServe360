namespace SafeServe360.DTOs
{
    public class CertificationDto
    {
        public string CertificationName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string? IssuedBy { get; set; }
        public int UserId { get; set; }
    }
}
