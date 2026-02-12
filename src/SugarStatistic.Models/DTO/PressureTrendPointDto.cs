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
