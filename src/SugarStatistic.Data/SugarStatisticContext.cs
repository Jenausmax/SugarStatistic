using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using SugarStatistic.Data.Configurations;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data;

public class SugarStatisticContext : DbContext
{
    public SugarStatisticContext(DbContextOptions<SugarStatisticContext> options) 
        : base(options)
    {
        Database.EnsureCreated();
        Database.MigrateAsync();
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

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var entities = ChangeTracker.Entries<Entity>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
            .ToList();

        foreach (var entity in entities)
        {
            entity.Entity.LastUpdate = DateTime.UtcNow;
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}