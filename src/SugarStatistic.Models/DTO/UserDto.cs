using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="User"/>.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="TelegramId">Id телеграмм пользователя.</param>
/// <param name="Email">Почта.</param>
/// <param name="Password">Пароль.</param>
public record UserDto(int Id, long? TelegramId, string? Email, string? Password);