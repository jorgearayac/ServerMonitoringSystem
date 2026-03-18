using System.Diagnostics;
using ServerMonitoring.Models;
using ServerMonitoring.Messaging;

namespace ServerMonitoring.Services;

public class StatisticsCollectorService : IDisposable
{
    // Get the current process name for performance counters
    private static readonly string processName = Process.GetCurrentProcess().ProcessName;

    private readonly IMessagePublisher _publisher;
    private readonly ServerStatisticsSettings _config;

    // Counters
    private readonly PerformanceCounter _cpuCounter = new("Process", "% Processor Time", processName);
    private readonly PerformanceCounter _usedMemory = new("Process", "Private Bytes", processName);
    private readonly PerformanceCounter _availableMemory = new("Memory", "Available MBytes");


    public StatisticsCollectorService(IMessagePublisher publisher, ServerStatisticsSettings config)
    {
        _publisher = publisher;
        _config = config;

        // first CPU read is always 0
        _cpuCounter.NextValue();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(_config.SamplingIntervalSeconds));

        // Wait one tick before collecting
        await timer.WaitForNextTickAsync(cancellationToken);

        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            try
            {
                var stats = CollectStatistics();
                var topic = $"ServerStatistics.{_config.ServerIdentifier}";
                await _publisher.PublishAsync(topic, stats);

                Console.WriteLine(
                    $"[{stats.Timestamp:HH:mm:ss}] Published to {topic} — " +
                    $"Available: {stats.AvailableMemory} MB, Mem: {stats.MemoryUsage} MB, " +
                    $"CPU: {stats.CpuUsage}%"
                    );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error collecting/publishing stats: {ex.Message}");
            }
        }
    }

    private ServerStatistics CollectStatistics()
    {
        // AvailableMemory in MB
        double availableMemoryMb = _availableMemory.NextValue();

        // MemoryUsage in bytes —> convert to MB
        double memoryUsageMb = _usedMemory.NextValue() / (1024.0 * 1024.0);

        // % CPU Usage
        double cpuUsage = _cpuCounter.NextValue();

        return new ServerStatistics
        {
            MemoryUsage = Math.Round(memoryUsageMb, 2),
            AvailableMemory = Math.Round(availableMemoryMb, 2),
            CpuUsage = Math.Round(cpuUsage, 2),
            Timestamp = DateTime.Now
        };
    }

    // Dispose method to clean up performance counters
    public void Dispose()
    {
        _cpuCounter?.Dispose();
        _usedMemory?.Dispose();
        _availableMemory?.Dispose();
    }
}