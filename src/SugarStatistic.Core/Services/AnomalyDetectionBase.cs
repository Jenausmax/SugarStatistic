using SugarStatistic.Models.DTO;

namespace SugarStatistic.Core.Services;

/// <summary>
/// Базовый класс для сервисов детекции аномалий.
/// Содержит методы расчёта IQR и определения статистических аномалий.
/// </summary>
public abstract class AnomalyDetectionBase : StatisticsServiceBase
{
    /// <summary>
    /// Рассчитать перцентиль методом линейной интерполяции.
    /// </summary>
    protected static double GetPercentile(List<double> sortedValues, double percentile)
    {
        var index = percentile / 100.0 * (sortedValues.Count - 1);
        var lower = (int)Math.Floor(index);
        var upper = (int)Math.Ceiling(index);

        if (lower == upper)
            return sortedValues[lower];

        var fraction = index - lower;
        return sortedValues[lower] + fraction * (sortedValues[upper] - sortedValues[lower]);
    }

    /// <summary>
    /// Построить IqrBoundsDto по списку значений и настройкам множителей.
    /// Возвращает null, если данных меньше минимального порога.
    /// </summary>
    protected static IqrBoundsDto? BuildIqrBounds(
        List<double> sortedValues,
        double warningMultiplier,
        double criticalMultiplier,
        int minDataPoints)
    {
        if (sortedValues.Count < minDataPoints)
            return null;

        var q1 = GetPercentile(sortedValues, 25);
        var q3 = GetPercentile(sortedValues, 75);
        var iqr = q3 - q1;

        return new IqrBoundsDto(
            Q1: Math.Round(q1, 2),
            Q3: Math.Round(q3, 2),
            Iqr: Math.Round(iqr, 2),
            WarningLow: Math.Round(q1 - warningMultiplier * iqr, 2),
            WarningHigh: Math.Round(q3 + warningMultiplier * iqr, 2),
            CriticalLow: Math.Round(q1 - criticalMultiplier * iqr, 2),
            CriticalHigh: Math.Round(q3 + criticalMultiplier * iqr, 2));
    }
}
