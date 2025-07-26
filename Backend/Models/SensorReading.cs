using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class SensorReading
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public double Temperature { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }
    }
}
