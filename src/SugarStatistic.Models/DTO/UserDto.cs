using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="User"/>.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Email">Почта.</param>
/// <param name="Password">Пароль.</param>
public record UserDto(int Id, string Email, string Password);