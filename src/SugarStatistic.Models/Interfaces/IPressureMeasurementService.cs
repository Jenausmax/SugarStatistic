using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.Interfaces;

public interface IPressureMeasurementService
{
    Task<List<PressureMeasurement>> GetAsync(CancellationToken cancellationToken);

    Task<PressureMeasurement?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<int> CreateAsync(PressureMeasurement entity, CancellationToken cancellationToken);
}