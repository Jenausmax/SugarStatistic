namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Настройки для использования сторонних LLM API (OpenAI, OpenRouter, polza.ai).
/// </summary>
public class LlmApiOptions
{
    /// <summary>
    /// Базовый URL API (например: https://api.openai.com/v1, https://api.polza.ai/v1).
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";

    /// <summary>
    /// API ключ для авторизации.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Имя модели для использования (например: gpt-4o-mini, openai/gpt-4o-mini).
    /// </summary>
    public string Model { get; set; } = "gpt-4o-mini";

    /// <summary>
    /// Таймаут запроса в секундах.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Температура генерации (0.0 - 2.0).
    /// Меньше значение = более детерминированные ответы.
    /// </summary>
    public double Temperature { get; set; } = 0.0;

    /// <summary>
    /// Максимальное количество токенов в ответе.
    /// </summary>
    public int MaxTokens { get; set; } = 256;
}
