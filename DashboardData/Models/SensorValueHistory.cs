using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorValueHistory
{
    internal double MeasuredValue;
    internal DateTime Date;

    [Key]
    public int Id { get; set; }

    public double Value { get; set; }

    public DateTime Timestamp { get; set; }

    // Foreign Key
    public int SensorDataId { get; set; }

    // Navigation
    public SensorData SensorData { get; set; }
    
}