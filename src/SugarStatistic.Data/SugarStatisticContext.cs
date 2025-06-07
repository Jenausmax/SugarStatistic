using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data.Configurations;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data;

public class SugarStatisticContext : DbContext
{
    public SugarStatisticContext(DbContextOptions<SugarStatisticContext> options) 
        : base(options)
    {
        Database.EnsureCreated();
    }
    
    public DbSet<PressureMeasurement> PressureMeasurements { get; set; } = null!;
    public DbSet<SugarMeasurement> SugarMeasurements { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SugarMeasurementConfiguration());
        modelBuilder.ApplyConfiguration(new SugarMeasurementConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}