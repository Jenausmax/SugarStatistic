using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.Interfaces;

/// <summary>
/// Сервис для получения статистических данных по измерениям сахара.
/// </summary>
public interface ISugarStatisticsService
{
    /// <summary>
    /// Получить общую статистику за всё время измерений.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Статистика за всё время.</returns>
    Task<SugarStatisticsOverallDto> GetOverallStatisticsAsync(
        string userEmail,
        CancellationToken cancellationToken);

    /// <summary>
    /// Получить средние значения за указанный период.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="timesAfterEating">Фильтр по времени после еды (0=до, 1=1ч, 2=2ч).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Статистика за период.</returns>
    Task<SugarStatisticsAverageDto> GetPeriodStatisticsAsync(
        string userEmail,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken);

    /// <summary>
    /// Получить тренды сахара с группировкой по периодам.
    /// </summary>
    /// <param name="userEmail">Email пользователя.</param>
    /// <param name="groupBy">Период группировки (день/неделя/месяц).</param>
    /// <param name="startDate">Начало периода (опционально).</param>
    /// <param name="endDate">Конец периода (опционально).</param>
    /// <param name="timesAfterEating">Фильтр по времени после еды (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Тренды сахара.</returns>
    Task<SugarTrendDto> GetTrendsAsync(
        string userEmail,
        TrendPeriod groupBy,
        DateTime? startDate,
        DateTime? endDate,
        int? timesAfterEating,
        CancellationToken cancellationToken);
}
