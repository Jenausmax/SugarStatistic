using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для трендов давления.
/// </summary>
public record PressureTrendDto(
    TrendPeriod GroupBy,
    DateRangeDto? Period,
    List<PressureTrendPointDto> Points
);
