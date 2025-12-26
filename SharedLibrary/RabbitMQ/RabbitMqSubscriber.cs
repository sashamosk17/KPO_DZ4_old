using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SharedLibrary.RabbitMQ;

/// <summary>
/// Подписчик на сообщения из RabbitMQ.
/// Слушает очередь и вызывает обработчик для каждого полученного сообщения.
/// </summary>
public class RabbitMqSubscriber : IMessageSubscriber, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqSubscriber(string hostName)
    {
        var factory = new ConnectionFactory { HostName = hostName };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public void Subscribe<T>(string queueName, Func<T, Task> handler) where T : class
    {
        _channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var message = JsonSerializer.Deserialize<T>(json);

            if (message is not null)
            {
                handler(message).GetAwaiter().GetResult();
            }

            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
