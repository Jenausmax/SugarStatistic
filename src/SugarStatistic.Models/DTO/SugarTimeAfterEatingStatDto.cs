using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// DTO для статистики по времени после еды.
/// </summary>
public record SugarTimeAfterEatingStatDto(
    SugarTimesMeasurementAfterEating Time,
    double Average,
    int Count
);
