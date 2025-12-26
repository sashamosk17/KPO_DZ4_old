namespace SharedLibrary.Messages;

/// <summary>
/// Команда из OrdersService в PaymentsService:
/// нужно попытаться списать деньги за заказ.
/// </summary>
public class PaymentRequestedMessage : IPaymentMessage
{
    public Guid MessageId { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
}
