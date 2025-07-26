//using Backend.Interfaces;
//using Backend.Models;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;

//namespace Backend.Services
//{
//    public class SensorMonitoringService : BackgroundService
//    {
//        private readonly IServiceScopeFactory _scopeFactory;

//        public SensorMonitoringService(IServiceScopeFactory scopeFactory)
//        {
//            _scopeFactory = scopeFactory;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                using (var scope = _scopeFactory.CreateScope())
//                {
//                    var sensorRepo = scope.ServiceProvider.GetRequiredService<ISensorReadingRepository>();
//                    var violationRepo = scope.ServiceProvider.GetRequiredService<IViolationLogRepository>();

//                    var sensorReadings = await sensorRepo.GetAllSensorReadingsAsync();
//                    var currentTime = DateTime.UtcNow;

//                    foreach (var reading in sensorReadings)
//                    {
//                        if (reading.Temperature < -10 || reading.Temperature > 14)
//                        {
//                            var hoursDiff = (currentTime - reading.Timestamp).TotalHours;
//                            string correctiveAction = hoursDiff > 24
//                                ? "Discard food and recalibrate equipment"
//                                : "Recalibrate equipment";

//                            var violation = new ViolationLog
//                            {
//                                SensorReadingId = reading.Id,
//                                Issue = $"Abnormal temperature ({reading.Temperature}°C) at {reading.Location}. Action: {correctiveAction}",
//                                DetectedAt = currentTime
//                            };

//                            await violationRepo.CreateViolationAsync(violation);
//                        }
//                    }
//                }

//                await Task.Yield(); // Yield control to avoid CPU overuse
//            }
//        }
//    }
//}
using Backend.Interfaces;
using Backend.Models;

public class SensorMonitoringService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public SensorMonitoringService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var sensorRepo = scope.ServiceProvider.GetRequiredService<ISensorReadingRepository>();
            var violationRepo = scope.ServiceProvider.GetRequiredService<IViolationLogRepository>();

            var readings = await sensorRepo.GetAllSensorReadingsAsync();

            foreach (var reading in readings)
            {
                if (reading.Temperature < -10 || reading.Temperature > 14)
                {
                    var existingViolation = await violationRepo.GetViolationBySensorReadingIdAsync(reading.Id);
                    if (existingViolation != null)
                        continue; // ✅ Already logged

                    var duration = DateTime.UtcNow - reading.Timestamp;
                    string issue = (duration.TotalHours > 24)
                        ? "Discard food and recalibrate equipment"
                        : "Recalibrate equipment";

                    var violation = new ViolationLog
                    {
                        SensorReadingId = reading.Id,
                        Issue = issue,
                        Location = reading.Location,
                        DetectedAt = DateTime.UtcNow
                    };

                    await violationRepo.CreateViolationAsync(violation);
                }
            }

            await Task.Delay(5000, stoppingToken); // Optional short delay to avoid CPU overuse
        }
    }
}
