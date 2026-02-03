namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Настройки подключения к Ollama
/// </summary>
public class OllamaOptions
{
    /// <summary>
    /// URL Ollama API (например, http://localhost:11434 или http://172.18.0.7:11434)
    /// </summary>
    public string Url { get; set; } = "http://localhost:11434";

    /// <summary>
    /// Модель для генерации (например, qwen2.5:3b-instruct-q4_K_M)
    /// </summary>
    public string Model { get; set; } = "qwen2.5:3b-instruct-q4_K_M";

    /// <summary>
    /// Таймаут запроса в секундах
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}
