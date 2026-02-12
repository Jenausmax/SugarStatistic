using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для трендов сахара.
/// </summary>
public record SugarTrendDto(
    TrendPeriod GroupBy,
    DateRangeDto? Period,
    List<SugarTrendPointDto> Points
);
