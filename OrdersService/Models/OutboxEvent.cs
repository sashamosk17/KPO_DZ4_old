namespace OrdersService.Models;

/// <summary>
/// Событие для шаблона Transactional Outbox.
/// Хранится в БД в той же транзакции, что и заказ,
/// затем отдельный воркер читает эти записи и публикует сообщения в очередь.
/// </summary>
public class OutboxEvent
{
    public Guid Id { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Тип события (например, PaymentRequested).
    /// Нужен, чтобы потребитель понимал, как десериализовать Payload.
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// JSON-представление полезной нагрузки события.
    /// </summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>
    /// Флаг, что событие уже успешно отправлено во внешнюю систему (RabbitMQ).
    /// </summary>
    public bool IsPublished { get; set; }
}
