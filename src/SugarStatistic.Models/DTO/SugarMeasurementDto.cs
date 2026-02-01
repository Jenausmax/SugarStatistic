using SugarStatistic.Models.Models;
using SugarStatistic.Models.Models.Enums;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="SugarMeasurement"/>.
/// </summary>
public record SugarMeasurementDto(int? Id,
    DateTime DateTime,
    string? Description,
    string UserEmail,
    double Value,
    SugarTimesMeasurementAfterEating? TimesAfterEating);