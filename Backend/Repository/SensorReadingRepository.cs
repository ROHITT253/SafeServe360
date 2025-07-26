using Backend.Models;
using Backend.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Backend.Data;

namespace Backend.Repositories
{
    public class SensorReadingRepository : ISensorReadingRepository
    {
        private readonly SafeServe360DbContext _context;

        public SensorReadingRepository(SafeServe360DbContext context)
        {
            _context = context;
        }

        public async Task<SensorReading> AddSensorReadingAsync(SensorReading sensorReading)
        {
            await _context.SensorReadings.AddAsync(sensorReading);
            await _context.SaveChangesAsync();
            return sensorReading;
        }

        public async Task<IEnumerable<SensorReading>> GetAllSensorReadingsAsync()
        {
            return await _context.SensorReadings.ToListAsync();
        }
        public async Task<SensorReading?> GetSensorReadingByIdAsync(int id)
        {
            return await _context.SensorReadings.FindAsync(id);
        }

    }
}
