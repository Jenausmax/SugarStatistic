using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Models.Interfaces;

public interface ISugarMeasurementService
{
    Task<List<SugarMeasurementDto>> GetAsync(CancellationToken cancellationToken);

    Task<SugarMeasurementDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<int> CreateAsync(SugarMeasurementDto measurementDto, CancellationToken cancellationToken);
}