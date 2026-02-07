using SugarStatistic.Models.DTO;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Базовый класс для статистических сервисов. Содержит общие вспомогательные методы.
/// </summary>
public abstract class StatisticsServiceBase
{
    /// <summary>
    /// Округлить значения статистики.
    /// </summary>
    protected static (double Average, double Min, double Max) RoundStats(
        double average, double min, double max, int decimals = 2)
    {
        return (Math.Round(average, decimals), min, max);
    }
}
