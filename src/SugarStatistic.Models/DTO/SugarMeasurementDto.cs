using SugarStatistic.Models.Models;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="SugarMeasurement"/>
/// </summary>
public record SugarMeasurementDto(
    DateTime DateTime,
    string? Description,
    int UserId,
    double Value,
    SugarTimesMeasurementAfterEating? TimesAfterEating);