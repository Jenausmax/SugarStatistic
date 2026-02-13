namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Унифицированный интерфейс для работы с разными LLM провайдерами.
/// </summary>
public interface ILlmClient
{
    /// <summary>
    /// Сгенерировать ответ на основе промпта.
    /// </summary>
    /// <param name="prompt">Промпт для LLM.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Сгенерированный текст.</returns>
    Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверить доступность LLM провайдера.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>True если провайдер доступен, иначе false.</returns>
    Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default);
}
