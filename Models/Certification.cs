using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SafeServe360.Models
{
    public class Certification
    {
        [Key]
        public int CertificationId { get; set; }

        [Required]
        public string CertificationName { get; set; }

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public string IssuedBy { get; set; }

        [Required]
        public int UserId { get; set; } // Foreign key to User table

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
