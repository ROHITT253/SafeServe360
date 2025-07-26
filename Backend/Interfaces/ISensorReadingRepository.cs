using Backend.Models;

namespace Backend.Interfaces
{
    public interface ISensorReadingRepository
    {
        Task<SensorReading> AddSensorReadingAsync(SensorReading sensorReading);
        Task<IEnumerable<SensorReading>> GetAllSensorReadingsAsync();
        Task<SensorReading?> GetSensorReadingByIdAsync(int id);
    }
}
