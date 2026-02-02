namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Режим работы Telegram бота.
/// </summary>
public enum BotMode
{
    /// <summary>
    /// Режим поллинга - бот периодически опрашивает Telegram API для получения обновлений.
    /// Подходит для локальной разработки и простых деплойментов.
    /// </summary>
    Polling = 0,

    /// <summary>
    /// Режим вебхуков - Telegram отправляет обновления на указанный URL.
    /// Подходит для продакшена с публичным HTTPS endpoint.
    /// Требует настроенного веб-сервера и публичного домена.
    /// </summary>
    Webhook = 1
}
