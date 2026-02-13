using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="PressureMeasurement"/>.
/// </summary>
public record PressureMeasurementDto(int? Id,
    DateTime DateTime,
    string? Description,
    string UserEmail,
    int UpperPressure,
    int LowerPressure);