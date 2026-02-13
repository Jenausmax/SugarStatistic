namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Настройки LLM парсера
/// </summary>
public class LlmParserOptions
{
    /// <summary>
    /// Включен ли LLM парсер
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Использовать fallback на regex при ошибке LLM
    /// </summary>
    public bool UseFallbackOnFailure { get; set; } = true;

    /// <summary>
    /// Максимальное количество retry для LLM
    /// </summary>
    public int MaxRetries { get; set; } = 2;

    /// <summary>
    /// Температура генерации (0.0 - детерминировано, 1.0 - креативно)
    /// </summary>
    public double Temperature { get; set; } = 0.0;

    /// <summary>
    /// Максимальное количество токенов в ответе
    /// </summary>
    public int MaxTokens { get; set; } = 256;
}
