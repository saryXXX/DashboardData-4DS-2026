using DashboardData.Models;
using DashboardData.Data;
using Microsoft.EntityFrameworkCore;

namespace DashboardData.Services
{
    public interface ISensorService
    {
        Task<List<SensorData>> GetSensorDataAsync();

        Task AddSensorAsync(SensorData sensorData);

        Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);
    }

    public class SensorService : ISensorService
    {
        private readonly AppDbContext _context;

        public SensorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SensorData>> GetSensorDataAsync()
        {
            return await _context.Sensors
                .Include(s => s.Location)
                .ToListAsync();
        }

        public async Task AddSensorAsync(SensorData sensorData)
        {
            _context.Sensors.Add(sensorData);

            await _context.SaveChangesAsync();
        }

        public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
        {
            return await _context.Sensors
                .Include(s => s.Location)
                .Where(s => s.Value > threshold)     
                .OrderByDescending(s => s.Value)     
                .ToListAsync();                     
        }
    }
}