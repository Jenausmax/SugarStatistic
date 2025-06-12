using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.Interfaces;

public interface ISugarMeasurementService
{
    Task<List<SugarMeasurement>> GetAsync(CancellationToken cancellationToken);

    Task<SugarMeasurement?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<int> CreateAsync(SugarMeasurement entity, CancellationToken cancellationToken);
}