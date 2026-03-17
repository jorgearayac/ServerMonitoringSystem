using System.Diagnostics;
using ServerMonitoring.Models;
using ServerMonitoring.Messaging;

namespace ServerMonitoring.Services;

public class StatisticsCollectorService
{
    private readonly IMessagePublisher _publisher;
    private readonly ServerStatisticsSettings _config;

    public StatisticsCollectorService(IMessagePublisher publisher, ServerStatisticsSettings config)
    {
        _publisher = publisher;
        _config = config;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(_config.SamplingIntervalSeconds));

        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            var stats = CollectStatistics();
            var topic = $"ServerStatistics.{_config.ServerIdentifier}";
            await _publisher.PublishAsync(topic, stats);
        }
    }

    private ServerStatistics CollectStatistics()
    {
        var availableMemoryCounter = new PerformanceCounter("Memory", "Available MBytes");
        var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");

        // First CPU read is always 0, so we discard it
        cpuCounter.NextValue();
        Thread.Sleep(500); // wait briefly before the real read

        return new ServerStatistics
        {
            AvailableMemory = availableMemoryCounter.NextValue(),
            MemoryUsage = ,// total - available, you'll need to figure out total RAM separately
            CpuUsage = cpuCounter.NextValue(),
            Timestamp = DateTime.Now
        };
    }
}