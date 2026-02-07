using SugarStatistic.Models.Models.Enums;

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

/// <summary>
/// DTO для диапазона дат.
/// </summary>
public record DateRangeDto(
    DateTime Start,
    DateTime End
);

/// <summary>
/// DTO для статистики по времени после еды.
/// </summary>
public record SugarTimeAfterEatingStatDto(
    SugarTimesMeasurementAfterEating Time,
    double Average,
    int Count
);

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
