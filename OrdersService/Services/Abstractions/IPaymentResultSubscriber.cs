namespace OrdersService.Services.Abstractions;

/// <summary>
/// Сервис, подписывающийся на результаты оплаты из очереди и обновляющий статусы заказов.
/// </summary>
public interface IPaymentResultSubscriber
{
    void Start();
}
