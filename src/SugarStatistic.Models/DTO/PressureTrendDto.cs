using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Одна точка тренда давления за период.
/// </summary>
public record PressureTrendPointDto(
    DateTime PeriodStart,
    double AvgSystolic,
    int MinSystolic,
    int MaxSystolic,
    double AvgDiastolic,
    int MinDiastolic,
    int MaxDiastolic,
    int Count
);

/// <summary>
/// DTO для трендов давления.
/// </summary>
public record PressureTrendDto(
    TrendPeriod GroupBy,
    DateRangeDto? Period,
    List<PressureTrendPointDto> Points
);
