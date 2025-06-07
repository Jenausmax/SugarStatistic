using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data.Configurations;

/// <summary>
/// Конфигурация <see cref="SugarMeasurement"/>.
/// </summary>
public class SugarMeasurementConfiguration : IEntityTypeConfiguration<SugarMeasurement>
{
    public void Configure(EntityTypeBuilder<SugarMeasurement> builder)
    {
        builder.ToTable("SugarMeasurement");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description);
        builder.Property(x => x.Value);
        builder.Property(x => x.DateTime).IsRequired();
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
        builder.Property(x => x.LastUpdate);
        builder.Property(x => x.TimesAfterEating);
        
        builder.HasOne(x => x.User)
            .WithMany(x => x.SugarMeasurements)
            .HasForeignKey(x => x.UserId);
    }
}