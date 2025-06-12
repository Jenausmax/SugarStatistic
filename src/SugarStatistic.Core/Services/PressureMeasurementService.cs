using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;


public class PressureMeasurementService(SugarStatisticContext dbContext) : IPressureMeasurementService
{
    public async Task<List<PressureMeasurement>> GetAsync(CancellationToken cancellationToken)
    {
        return await dbContext.PressureMeasurements.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<PressureMeasurement?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.PressureMeasurements
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<int> CreateAsync(PressureMeasurement entity, CancellationToken cancellationToken)
    {
        var sugarMeasurement = await dbContext
            .PressureMeasurements.AddAsync(entity, cancellationToken);
        return sugarMeasurement.Entity.Id;
    }
}