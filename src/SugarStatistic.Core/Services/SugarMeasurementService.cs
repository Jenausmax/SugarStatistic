using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Services;

public class SugarMeasurementService(IMapper mapper, SugarStatisticContextBase dbContext) : ISugarMeasurementService
{
    public async Task<List<SugarMeasurementDto>> GetAsync(CancellationToken cancellationToken)
    {
        var measurements = await dbContext.SugarMeasurements.ToListAsync(cancellationToken: cancellationToken);
        
        if (!measurements.Any()) return new List<SugarMeasurementDto>();
        
        var sugarMeasurementDtos = new List<SugarMeasurementDto>();
        foreach (var sugarMeasurement in measurements)
        {
            sugarMeasurementDtos.Add(mapper.Map<SugarMeasurementDto>(sugarMeasurement));
        }
        
        return sugarMeasurementDtos;
    }

    public async Task<SugarMeasurementDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var measurement = await dbContext.SugarMeasurements
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken: cancellationToken);
        
        return mapper.Map<SugarMeasurementDto>(measurement);
    }

    public async Task<int> CreateAsync(SugarMeasurementDto measurementDto, CancellationToken cancellationToken)
    {
        var sugarMeasurement = await dbContext
            .SugarMeasurements.AddAsync(mapper.Map<SugarMeasurement>(measurementDto), cancellationToken);
        await  dbContext.SaveChangesAsync(cancellationToken);
        
        return sugarMeasurement.Entity.Id;
    }
}