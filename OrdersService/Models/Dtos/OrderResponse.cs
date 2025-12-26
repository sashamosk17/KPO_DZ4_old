using OrdersService.Models;

namespace OrdersService.Models.Dtos;
/// <summary>
/// Ответ с информацией о заказе
/// </summary>
public class OrderResponse
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }
}
