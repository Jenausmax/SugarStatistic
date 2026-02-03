namespace SugarStatistic.TelegramBot.Services.Llm;

/// <summary>
/// Сервис для извлечения измерений из естественного языка с помощью LLM
/// </summary>
public interface ILlmParserService
{
    /// <summary>
    /// Извлечь измерение из текста сообщения
    /// </summary>
    /// <param name="text">Текст сообщения</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Результат извлечения измерения</returns>
    Task<MeasurementExtraction> ExtractMeasurementAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверить доступность LLM парсера
    /// </summary>
    Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default);
}
