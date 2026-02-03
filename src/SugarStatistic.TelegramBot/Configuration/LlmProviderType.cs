namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Тип провайдера LLM для парсинга измерений.
/// </summary>
public enum LlmProviderType
{
    /// <summary>
    /// Локальная модель Ollama (запускается в Docker контейнере).
    /// </summary>
    Ollama = 0,

    /// <summary>
    /// Стороннее API (OpenAI, OpenRouter, polza.ai и другие).
    /// </summary>
    Api = 1
}
