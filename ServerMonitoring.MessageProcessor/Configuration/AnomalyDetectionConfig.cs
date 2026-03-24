namespace ServerMonitoring.MessageProcessor.Configuration;

// Mirrors AnomalyDetectionConfig section in appsettings.json
// Thresholds are expressed as percentages (e.g. 0.8 = 80%)
public class AnomalyDetectionConfig
{
    public double MemoryUsageAnomalyThresholdPercentage { get; set; }
    public double CpuUsageAnomalyThresholdPercentage { get; set; }
    public double MemoryUsageThresholdPercentage { get; set; }
    public double CpuUsageThresholdPercentage { get; set; }
}