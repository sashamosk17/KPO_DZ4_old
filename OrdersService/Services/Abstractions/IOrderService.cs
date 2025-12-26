using OrdersService.Models;
using OrdersService.Models.Dtos;

namespace OrdersService.Services.Abstractions;

/// <summary>
/// Сервис работы с заказами.
/// Отвечает за создание заказа и чтение его состояния,
/// инкапсулирует логику Transactional Outbox.
/// </summary>
public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<OrderResponse>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken cancellationToken = default);
}
