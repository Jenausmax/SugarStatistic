using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data.Configurations;

/// <summary>
/// Конфигурация <see cref="PressureMeasurement"/>.
/// </summary>
public class PressureMeasurementConfiguration : IEntityTypeConfiguration<PressureMeasurement>
{
    public void Configure(EntityTypeBuilder<PressureMeasurement> builder)
    {
        builder.ToTable("PressureMeasurement");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description);
        builder.Property(x => x.DateTime).IsRequired();
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
        builder.Property(x => x.LastUpdate);
        builder.Property(x => x.LowerPressure);
        builder.Property(x => x.UpperPressure);
        
        builder.HasOne(x => x.User)
            .WithMany(x => x.PressureMeasurements)
            .HasForeignKey(x => x.UserId);
    }
}