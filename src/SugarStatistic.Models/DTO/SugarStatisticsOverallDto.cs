namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для общей статистики сахара за всё время.
/// </summary>
public record SugarStatisticsOverallDto(
    double Average,
    double Min,
    double Max,
    int Count,
    List<SugarTimeAfterEatingStatDto> ByTimeAfterEating
);
