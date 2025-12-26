namespace PaymentsService.Models.Dtos;

/// <summary>
/// Запрос на создание нового счёта пользователя.
/// </summary>
public class CreateAccountRequest
{
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
}
