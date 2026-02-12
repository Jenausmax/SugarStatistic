namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для общей статистики давления за всё время.
/// </summary>
public record PressureStatisticsOverallDto(
    double AverageSystolic,
    double MinSystolic,
    double MaxSystolic,
    double AverageDiastolic,
    double MinDiastolic,
    double MaxDiastolic,
    int Count
);
