using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorValueHistory
{
    [Key]
    public int Id { get; set; }

    public double Value { get; set; }

    public DateTime Timestamp { get; set; }

    // Foreign Key
    public int SensorDataId { get; set; }

    // Navigation
    public SensorData SensorData { get; set; }
    
}