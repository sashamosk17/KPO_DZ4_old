namespace PaymentsService.Models;

/// <summary>
/// Outbox-событие платёжного сервиса.
/// Используется для публикации результата оплаты в очередь.
/// </summary>
public class OutboxEvent
{
    public Guid Id { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string EventType { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public bool IsPublished { get; set; }
}
