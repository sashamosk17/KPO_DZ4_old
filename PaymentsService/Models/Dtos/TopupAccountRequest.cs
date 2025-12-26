namespace PaymentsService.Models.Dtos;

/// <summary>
/// Запрос на пополнение счёта пользователя на указанную сумму.
/// </summary>
public class TopupAccountRequest
{
    public Guid UserId { get; set; }

    public decimal Amount { get; set; }
}
