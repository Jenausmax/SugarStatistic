using SugarStatistic.Models.DTO;

namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Сервис для обнаружения аномалий в измерениях давления.
/// </summary>
public interface IPressureAnomalyService
{
    /// <summary>
    /// Получить отчёт об аномалиях давления для пользователя.
    /// </summary>
    Task<PressureAnomalyReportDto> GetAnomaliesAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken);
}
