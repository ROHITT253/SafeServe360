using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class SafeServe360DbContext:DbContext
    {
        public SafeServe360DbContext(DbContextOptions<SafeServe360DbContext> options) :base(options)
        {
            
        }
        public DbSet<SensorReading> SensorReadings { get; set; }
        public DbSet<ViolationLog> ViolationLogs { get; set; }
    }
}
