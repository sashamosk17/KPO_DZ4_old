using Microsoft.AspNetCore.SignalR;
using OrdersService.Hubs;
using OrdersService.Models;
using OrdersService.Services.Abstractions;
using SharedLibrary.Messages;
using SharedLibrary.RabbitMQ;

namespace OrdersService.Services;

/// <summary>
/// Подписчик на результаты оплаты из RabbitMQ.
/// Слушает очередь payments.results, обновляет статусы заказов
/// и отправляет уведомления клиентам через SignalR.
/// </summary>
public class PaymentResultSubscriber : IPaymentResultSubscriber
{
    private readonly IMessageSubscriber _messageSubscriber;
    private readonly IServiceProvider _serviceProvider;

    public PaymentResultSubscriber(IMessageSubscriber messageSubscriber, IServiceProvider serviceProvider)
    {
        _messageSubscriber = messageSubscriber;
        _serviceProvider = serviceProvider;
    }

    public void Start()
    {
        _messageSubscriber.Subscribe<PaymentProcessedMessage>("payments.results", async message =>
        {
            using var scope = _serviceProvider.CreateScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
            var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<OrderStatusHub>>();

            var newStatus = message.IsSuccess ? OrderStatus.Finished : OrderStatus.Cancelled;

            await orderService.UpdateOrderStatusAsync(message.OrderId, newStatus);

            await hubContext.Clients.Group(message.OrderId.ToString())
                .SendAsync("OrderStatusChanged", new
                {
                    OrderId = message.OrderId,
                    Status = newStatus.ToString(),
                    IsSuccess = message.IsSuccess
                });
        });
    }
}
