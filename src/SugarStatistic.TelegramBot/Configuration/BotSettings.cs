namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Настройки Telegram бота.
/// </summary>
public class BotSettings
{
    /// <summary>
    /// Токен бота, полученный от @BotFather.
    /// </summary>
    public const string SectionName = "Bot";

    /// <summary>
    /// Токен бота, полученный от @BotFather.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Режим работы бота (Polling или Webhook).
    /// </summary>
    public BotMode Mode { get; set; } = BotMode.Polling;

    /// <summary>
    /// URL для вебхука (только если Mode = Webhook).
    /// Пример: https://yourdomain.com/api/telegram/webhook
    /// </summary>
    public string? WebhookUrl { get; set; }

    /// <summary>
    /// Таймаут для получения обновлений в режиме Polling (в секундах).
    /// По умолчанию: 30 секунд.
    /// </summary>
    public int PollingTimeout { get; set; } = 30;

    /// <summary>
    /// URL SugarStatistic API.
    /// Пример: https://api.sugarstat.com
    /// </summary>
    public string ApiUrl { get; set; } = string.Empty;

    /// <summary>
    /// Токен для доступа к SugarStatistic API (из секции ValidTokens).
    /// </summary>
    public string ApiToken { get; set; } = string.Empty;
}
