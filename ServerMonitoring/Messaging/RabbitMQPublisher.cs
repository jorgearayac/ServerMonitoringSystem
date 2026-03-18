using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace ServerMonitoring.Messaging;

// RabbitMQ implementation of IMessagePublisher
// Publishes JSON messages to a topic exchange
public class RabbitMqPublisher : IMessagePublisher
{
    private const string exchangeName = "server_statistics_exchange";

    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(string hostName = "localhost")
    {
        var factory = new ConnectionFactory { HostName = hostName };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);
    }

    public Task PublishAsync<T>(string topic, T message) 
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = _channel.CreateBasicProperties();
        properties.ContentType = "application/json";
        properties.Persistent = true;

        _channel.BasicPublish(
            exchange: exchangeName,
            routingKey: topic,
            basicProperties: properties,
            body: body);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Dispose method to clean up RabbitMQ connections and channels
    /// </summary>
    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}