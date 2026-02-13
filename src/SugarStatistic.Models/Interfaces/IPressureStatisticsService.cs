using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Сервис для получения статистических данных по измерениям давления.
/// </summary>
public interface IPressureStatisticsService
{
    /// <summary>
    /// Получить общую статистику за всё время измерений.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Статистика за всё время.</returns>
    Task<PressureStatisticsOverallDto> GetOverallStatisticsAsync(
        string userEmail,
        CancellationToken cancellationToken);

    /// <summary>
    /// Получить средние значения за указанный период.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Статистика за период.</returns>
    Task<PressureStatisticsPeriodDto> GetPeriodStatisticsAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken);

    /// <summary>
    /// Получить тренды давления с группировкой по периодам.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="groupBy">Период группировки (день/неделя/месяц).</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Тренды давления.</returns>
    Task<PressureTrendDto> GetTrendsAsync(
        string userEmail,
        TrendPeriod groupBy,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken);
}
