using System;
using System.Collections.Generic;
using System.Text;

namespace ServerMonitoring.MessageProcessor.Models;

public class Alert
{
    public string AlertType { get; set; } = string.Empty; // "Anomaly Alert" or "High Usage Alert"
    public string ServerIdentifier { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
