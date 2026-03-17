using System;

namespace ServerMonitoring.Models;

// Class to mirror appsettings.json configuration
public class ServerStatisticsSettings
{
    public int SamplingIntervalSeconds { get; set; }
    public string ServerIdentifier { get; set; } = string.Empty;
}