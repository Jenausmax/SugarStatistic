using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Одна точка тренда сахара за период.
/// </summary>
public record SugarTrendPointDto(
    DateTime PeriodStart,
    double Average,
    double Min,
    double Max,
    int Count
);

/// <summary>
/// DTO для трендов сахара.
/// </summary>
public record SugarTrendDto(
    TrendPeriod GroupBy,
    DateRangeDto? Period,
    List<SugarTrendPointDto> Points
);
