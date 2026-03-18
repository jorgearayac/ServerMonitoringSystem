namespace ServerMonitoring.Messaging;

// Abstraction for message publishing
// This ensures the code is not tightly coupled to RabbitMQ
public interface IMessagePublisher
{
    Task PublishAsync<T>(string topic, T message);
}