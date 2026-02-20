using SugarStatistic.Models.DTO;

namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Сервис для обнаружения аномалий в измерениях сахара.
/// </summary>
public interface ISugarAnomalyService
{
    /// <summary>
    /// Получить отчёт об аномалиях сахара для пользователя.
    /// </summary>
    Task<SugarAnomalyReportDto> GetAnomaliesAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken);
}
