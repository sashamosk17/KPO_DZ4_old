namespace SharedLibrary.Messages;

/// <summary>
/// Результат обработки оплаты из PaymentsService в OrdersService.
/// </summary>
public class PaymentProcessedMessage : IPaymentMessage
{
    public Guid MessageId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public bool IsSuccess { get; set; }
}
