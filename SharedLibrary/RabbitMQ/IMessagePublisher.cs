namespace SharedLibrary.RabbitMQ;

/// <summary>
/// Интерфейс для публикации сообщений в очередь.
/// </summary>
public interface IMessagePublisher
{
    void Publish<T>(string queueName, T message) where T : class;
}
