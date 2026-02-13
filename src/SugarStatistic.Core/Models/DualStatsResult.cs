namespace SugarStatistic.Core.Models;

/// <summary>
/// Результат расчёта статистики для двух показателей.
/// </summary>
public record DualStatsResult(
    double PrimaryAvg, int PrimaryMin, int PrimaryMax,
    double SecondaryAvg, int SecondaryMin, int SecondaryMax,
    int Count
);
