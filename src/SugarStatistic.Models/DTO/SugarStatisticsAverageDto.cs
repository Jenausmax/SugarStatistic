namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для средних значений сахара за период.
/// </summary>
public record SugarStatisticsAverageDto(
    double Average,
    double Min,
    double Max,
    int Count,
    DateRangeDto? Period
);
