using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class SugarMeasurementService
{
    private readonly SugarStatisticContext _db;

    public SugarMeasurementService(SugarStatisticContext db)
    {
        _db = db;
    }

    public async Task<List<SugarMeasurement>> GetAsync()
    {
        return await _db.SugarMeasurements.ToListAsync();
    }

    public async Task<SugarMeasurement?> GetByIdAsync(int id)
    {
        return await _db.SugarMeasurements
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<int> CreateAsync(SugarMeasurement entity)
    {
        var sugarMeasurement = await _db.SugarMeasurements.AddAsync(entity);
        return sugarMeasurement.Entity.Id;
    }
}