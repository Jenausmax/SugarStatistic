namespace SugarStatistic.Models.DTO;

/// <summary>
/// Рассчитанные границы IQR для двух показателей давления.
/// </summary>
public record DualIqrBoundsDto(
    IqrBoundsDto Systolic,
    IqrBoundsDto Diastolic);
