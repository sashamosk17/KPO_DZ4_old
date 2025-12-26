namespace SharedLibrary.RabbitMQ;

/// <summary>
/// Интерфейс для подписки на сообщения из очереди.
/// </summary>
public interface IMessageSubscriber
{
    void Subscribe<T>(string queueName, Func<T, Task> handler) where T : class;
}
