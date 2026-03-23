namespace ServerMonitoring.MessageProcessor.Models;

// Define a class for server statistics
public class ServerStatistics
{
    public String ServerIdentifier { get; set; } = string.Empty;
    public double MemoryUsage { get; set; } // in MB
    public double AvailableMemory { get; set; } // in MB
    public double CpuUsage { get; set; }
    public DateTime Timestamp { get; set; }
}
