using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.DTO;

/// <summary>
/// Dto <see cref="PressureMeasurement"/>.
/// </summary>
public record PressureMeasurementDto(int? Id,
    DateTime DateTime,
    string? Description,
    int UserId,
    int UpperPressure,
    int LowerPressure);