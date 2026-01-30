using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class PressureMeasurementService(IMapper mapper, SugarStatisticContextBase dbContext) : IPressureMeasurementService
{
    public async Task<List<PressureMeasurementDto>> GetAsync(CancellationToken cancellationToken)
    {
        var measurements = await dbContext.PressureMeasurements
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (!measurements.Any()) return new List<PressureMeasurementDto>();
        
        var pressureMeasurementDtos = new List<PressureMeasurementDto>();
        foreach (var measurement in measurements)
        {
            pressureMeasurementDtos.Add(mapper.Map<PressureMeasurementDto>(measurement));
        }
        
        return pressureMeasurementDtos;
    }

    public async Task<PressureMeasurementDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var measurement = await dbContext.PressureMeasurements
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken: cancellationToken);
        
        if (measurement == null) return null;
        
        return mapper.Map<PressureMeasurementDto>(measurement);
    }

    public async Task<int> CreateAsync(PressureMeasurementDto pressureMeasurementDto, CancellationToken cancellationToken)
    {
        var sugarMeasurement = await dbContext
            .PressureMeasurements.AddAsync(mapper.Map<PressureMeasurement>(pressureMeasurementDto), cancellationToken);
        await  dbContext.SaveChangesAsync(cancellationToken);
        
        return sugarMeasurement.Entity.Id;
    }
}