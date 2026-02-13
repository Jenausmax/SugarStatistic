namespace SugarStatistic.TelegramBot.Infrastructure.Api;

/// <summary>
/// Настройки SugarStatistic API.
/// </summary>
public class SugarStatisticApiOptions
{
    /// <summary>
    /// Имя секции в конфигурации.
    /// </summary>
    public const string SectionName = "SugarStatisticApi";

    /// <summary>
    /// Базовый URL API.
    /// </summary>
    /// <example>http://localhost:5000</example>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Токен авторизации (из секции ValidTokens в API).
    /// </summary>
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>
    /// Таймаут запросов (в секундах).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Количество повторных попыток при ошибках.
    /// </summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>
    /// Задержка между retry (в секундах).
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 2;
}
