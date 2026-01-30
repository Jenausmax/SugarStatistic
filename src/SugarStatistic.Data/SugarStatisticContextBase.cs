using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data.Configurations;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data;

/// <summary>
/// Абстрактный базовый класс для контекстов базы данных.
/// Содержит общую логику для PostgreSQL и SQLite реализаций.
/// </summary>
public abstract class SugarStatisticContextBase : DbContext, ISugarStatisticContext
{
    protected SugarStatisticContextBase(DbContextOptions options)
        : base(options)
    {
    }

    /// <inheritdoc />
    public DbSet<PressureMeasurement> PressureMeasurements { get; set; } = null!;

    /// <inheritdoc />
    public DbSet<SugarMeasurement> SugarMeasurements { get; set; } = null!;

    /// <inheritdoc />
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Настройка модели базы данных.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Применяем конфигурации всех сущностей
        modelBuilder.ApplyConfiguration(new SugarMeasurementConfiguration());
        modelBuilder.ApplyConfiguration(new PressureMeasurementConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// Сохранение изменений с автоматическим обновлением поля LastUpdate.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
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
