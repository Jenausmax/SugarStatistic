using Telegram.Bot;
using Telegram.Bot.Types;

namespace SugarStatistic.TelegramBot.Services;

/// <summary>
/// Интерфейс сервиса Telegram бота.
/// </summary>
public interface IBotService
{
    /// <summary>
    /// Запуск бота в зависимости от режима (Polling или Webhook).
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Остановка бота.
    /// </summary>
    Task StopAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Обработка входящего обновления от Telegram.
    /// </summary>
    Task HandleUpdateAsync(Update update, CancellationToken cancellationToken);

    /// <summary>
    /// Обработка ошибок.
    /// </summary>
    Task HandleErrorAsync(Exception exception, CancellationToken cancellationToken);
}
