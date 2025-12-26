using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Services.Abstractions;
using SharedLibrary.Messages;
using SharedLibrary.RabbitMQ;

namespace OrdersService.Services;

/// <summary>
/// Воркер для отправки событий из Outbox в RabbitMQ.
/// Читает неотправленные события из БД и публикует их в очередь,
/// затем помечает как отправленные.
/// </summary>
public class OutboxPublisher : IOutboxPublisher
{
    private readonly OrdersDbContext _dbContext;
    private readonly IMessagePublisher _messagePublisher;

    public OutboxPublisher(OrdersDbContext dbContext, IMessagePublisher messagePublisher)
    {
        _dbContext = dbContext;
        _messagePublisher = messagePublisher;
    }

    public async Task PublishPendingEventsAsync(CancellationToken cancellationToken = default)
    {
        var pendingEvents = await _dbContext.OutboxEvents
            .Where(e => !e.IsPublished)
            .Take(10)
            .ToListAsync(cancellationToken);

        foreach (var @event in pendingEvents)
        {
            if (@event.EventType == "PaymentRequested")
            {
                var message = JsonSerializer.Deserialize<PaymentRequestedMessage>(@event.Payload);
                if (message is not null)
                {
                    _messagePublisher.Publish("payments.commands", message);
                }
            }

            @event.IsPublished = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
