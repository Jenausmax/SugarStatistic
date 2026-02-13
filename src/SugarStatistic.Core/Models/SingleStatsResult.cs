namespace SugarStatistic.Core.Models;

/// <summary>
/// Результат расчёта статистики для одного показателя.
/// </summary>
public record SingleStatsResult(
    double Average, double Min, double Max, int Count
);
