using PaymentsService.Services.Abstractions;
using SharedLibrary.Messages;
using SharedLibrary.RabbitMQ;

namespace PaymentsService.Services;

/// <summary>
/// Подписчик на команды оплаты из RabbitMQ.
/// Слушает очередь payments.commands и передаёт сообщения в PaymentProcessor.
/// </summary>
public class PaymentCommandSubscriber : IPaymentCommandSubscriber
{
    private readonly IMessageSubscriber _messageSubscriber;
    private readonly IServiceProvider _serviceProvider;

    public PaymentCommandSubscriber(IMessageSubscriber messageSubscriber, IServiceProvider serviceProvider)
    {
        _messageSubscriber = messageSubscriber;
        _serviceProvider = serviceProvider;
    }

    public void Start()
    {
        _messageSubscriber.Subscribe<PaymentRequestedMessage>("payments.commands", async message =>
        {
            using var scope = _serviceProvider.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<IPaymentProcessor>();

            await processor.ProcessPaymentAsync(
                message.MessageId.ToString(),
                message.UserId,
                message.OrderId,
                message.Amount);
        });
    }
}
