namespace PaymentsService.Models;

/// <summary>
/// Событие входящей очереди (Transactional Inbox).
/// Нужен для идемпотентной обработки команд оплаты,
/// чтобы одно и то же сообщение не обработалось дважды.
/// </summary>
public class InboxEvent
{
    public Guid Id { get; set; }

    public string MessageId { get; set; } = string.Empty;

    public string EventType { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public bool IsProcessed { get; set; }
}
