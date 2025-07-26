using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class ViolationLog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("SensorReading")]
        public int SensorReadingId { get; set; }
        public string Location { get; set; }
        public string Issue { get; set; }

        public DateTime DetectedAt { get; set; }
        public DateTime ViolationCreatedAt { get; set; } = DateTime.UtcNow;

        public SensorReading? SensorReading { get; set; }
    }
}