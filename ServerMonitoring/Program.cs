using Microsoft.Extensions.Configuration;
using ServerMonitoring.Models;
using ServerMonitoring.Messaging;
using ServerMonitoring.Services;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Build configuration from appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        // Bind the config section to our settings class
        var settings = new ServerStatisticsSettings();
        configuration.GetSection("ServerStatisticsConfig").Bind(settings);

        // Create the publisher and the collector service
        using var publisher = new RabbitMqPublisher();
        using var collector = new StatisticsCollectorService(publisher, settings);

        // Set up cancellation so Ctrl+C stops the service gracefully
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        Console.WriteLine($"=== Server Statistics Collection Service ===");
        Console.WriteLine($"Server: {settings.ServerIdentifier}");
        Console.WriteLine($"Sampling interval: {settings.SamplingIntervalSeconds}[s]");
        Console.WriteLine("Press Ctrl+C to stop.\n");

        try
        {
            await collector.StartAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\n Service stopped.");
        }
    }
}