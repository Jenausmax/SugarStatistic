using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.Interfaces;

public interface IUserService
{
    /// <summary>
    /// Производит аутентификацию пользователя и возвращает объект User при успешном входе.
    /// </summary>
    /// <param name="username">Имя пользователя для аутентификации (может быть email или логин).</param>
    /// <param name="password">Пароль пользователя для аутентификации.</param>
    /// <param name="cancellationToken">Токен отмены операции для прерывания запроса.</param>
    /// <returns>Задача, представляющая асинхронную операцию логина и возвращающая объект User при успех или null если пользователь не найден.</returns>
    /// <remarks>Метод проверяет введенные данные с базой данных и устанавливает сессию пользователя при успешном входе.</remarks>
    Task<User?> LoginAsync(string username, string password, CancellationToken cancellationToken);
    
    /// <summary>
    /// Создает объект <see cref="User"/> с указанными параметрами асинхронно.
    /// </summary>
    /// <param name="telegramId">Уникальный идентификатор пользователя в Telegram.</param>
    /// <param name="email">Электронная почта пользователя (опционально).</param>
    /// <param name="password">Пароль пользователя (опционально).</param>
    /// <param name="cancellationToken">Токен отмены операции для возможности прерывания запроса.</param>
    /// <returns>Задача, представляющая асинхронную операцию создания записи и возвращающая ID созданного юзера.</returns>
    /// <remarks>Метод использует токен отмены для обеспечения возможности прерывания операции извне.</remarks>
    Task<int> CreateAsync(long telegramId, string? email, string? password, CancellationToken cancellationToken);
}