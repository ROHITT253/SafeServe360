using Backend.Data;
using Backend.Interfaces;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Backend.Repositories
{
    public class ViolationLogRepository : IViolationLogRepository
    {
        private readonly SafeServe360DbContext _context;

        public ViolationLogRepository(SafeServe360DbContext context)
        {
            _context = context;
        }

        public async Task<ViolationLog> CreateViolationAsync(ViolationLog log)
        {
            await _context.ViolationLogs.AddAsync(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<IEnumerable<ViolationLog>> GetAllAsync()
        {
            return await _context.ViolationLogs
                .Include(v => v.SensorReading) // Optional: include related sensor data
                .ToListAsync();
        }

        public Task<IEnumerable<ViolationLog>> GetAllViolationAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<ViolationLog?> GetByIdAsync(int id)
        {
            return await _context.ViolationLogs
                .Include(v => v.SensorReading) // Optional
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public Task<ViolationLog?> GetViolationByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<ViolationLog?> GetViolationBySensorReadingIdAsync(int sensorReadingId)
        {
            return await _context.ViolationLogs
                .FirstOrDefaultAsync(v => v.SensorReadingId == sensorReadingId);
        }

    }
}
