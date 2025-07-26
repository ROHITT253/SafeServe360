using Backend.Models;

namespace Backend.Interfaces
{
    public interface IViolationLogRepository
    {
        Task<ViolationLog> CreateViolationAsync(ViolationLog log);
        Task<IEnumerable<ViolationLog>> GetAllViolationAsync();
        Task<ViolationLog?> GetViolationByIdAsync(int id);
        Task<ViolationLog?> GetViolationBySensorReadingIdAsync(int sensorReadingId);

    }
}
