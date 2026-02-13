using SugarStatistic.Models.DTO;

namespace SugarStatistic.Models.Interfaces;

public interface IPressureMeasurementService
{
    Task<List<PressureMeasurementDto>> GetAsync(CancellationToken cancellationToken);

    Task<PressureMeasurementDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<int> CreateAsync(PressureMeasurementDto pressureMeasurementDto, CancellationToken cancellationToken);
}