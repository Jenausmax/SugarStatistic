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
