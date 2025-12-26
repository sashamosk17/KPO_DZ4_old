using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using PaymentsService.Services.Abstractions;
using SharedLibrary.Messages;
using SharedLibrary.RabbitMQ;

namespace PaymentsService.Services;

/// <summary>
/// Воркер для отправки событий из Outbox в RabbitMQ.
/// Читает неотправленные события из БД и публикует их в очередь результатов оплаты.
/// </summary>
public class OutboxPublisher : IOutboxPublisher
{
    private readonly PaymentsDbContext _dbContext;
    private readonly IMessagePublisher _messagePublisher;

    public OutboxPublisher(PaymentsDbContext dbContext, IMessagePublisher messagePublisher)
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
            if (@event.EventType == "PaymentProcessed")
            {
                var message = JsonSerializer.Deserialize<PaymentProcessedMessage>(@event.Payload);
                if (message is not null)
                {
                    _messagePublisher.Publish("payments.results", message);
                }
            }

            @event.IsPublished = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
