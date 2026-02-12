namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для статистики давления за период.
/// </summary>
public record PressureStatisticsPeriodDto(
    double AverageSystolic,
    double MinSystolic,
    double MaxSystolic,
    double AverageDiastolic,
    double MinDiastolic,
    double MaxDiastolic,
    int Count,
    DateRangeDto? Period
);
