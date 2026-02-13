namespace SugarStatistic.TelegramBot.Configuration;

/// <summary>
/// Настройки провайдера LLM для парсинга измерений.
/// </summary>
public class LlmProviderOptions
{
    /// <summary>
    /// Тип провайдера (локальная Ollama или стороннее API).
    /// </summary>
    public LlmProviderType Type { get; set; } = LlmProviderType.Ollama;

    /// <summary>
    /// Настройки для стороннего API.
    /// Используются когда Type = LlmProviderType.Api.
    /// </summary>
    public LlmApiOptions Api { get; set; } = new();

    /// <summary>
    /// Настройки для локальной Ollama.
    /// Используются когда Type = LlmProviderType.Ollama.
    /// </summary>
    public OllamaOptions Ollama { get; set; } = new();
}
