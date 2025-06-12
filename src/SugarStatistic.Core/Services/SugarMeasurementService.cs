using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class SugarMeasurementService(SugarStatisticContext dbContext) : ISugarMeasurementService
{
    public async Task<List<SugarMeasurement>> GetAsync(CancellationToken cancellationToken)
    {
        return await dbContext.SugarMeasurements.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<SugarMeasurement?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.SugarMeasurements
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<int> CreateAsync(SugarMeasurement entity, CancellationToken cancellationToken)
    {
        var sugarMeasurement = await dbContext
            .SugarMeasurements.AddAsync(entity, cancellationToken);
        return sugarMeasurement.Entity.Id;
    }
}