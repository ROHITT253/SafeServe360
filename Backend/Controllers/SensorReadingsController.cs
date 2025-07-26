using Backend.Interfaces;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorReadingsController : ControllerBase
    {
        private readonly ISensorReadingRepository _sensorReadingRepository;

        public SensorReadingsController(ISensorReadingRepository sensorReadingRepository)
        {
            _sensorReadingRepository = sensorReadingRepository;
        }

        // POST: api/SensorReadings
        [HttpPost]
        public async Task<IActionResult> AddSensorReading([FromBody] SensorReading sensorReading)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _sensorReadingRepository.AddSensorReadingAsync(sensorReading);
                return CreatedAtAction(nameof(GetSensorReadingById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        // GET: api/SensorReadings/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSensorReadingById(int id)
        {
            try
            {
                var reading = await _sensorReadingRepository.GetSensorReadingByIdAsync(id);

                if (reading == null)
                    return NotFound($"Sensor reading with ID {id} not found.");

                return Ok(reading);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        // GET: api/SensorReadings
        [HttpGet]
        public async Task<IActionResult> GetAllSensorReadings()
        {
            try
            {
                var readings = await _sensorReadingRepository.GetAllSensorReadingsAsync();
                return Ok(readings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}
