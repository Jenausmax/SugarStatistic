using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data.Configurations;

/// <summary>
/// Конфигурация <see cref="User"/>.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Email);
        builder.Property(x => x.Password);
        builder.Property(x => x.TelegramId);
        builder.Property(x => x.Salt);
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
        builder.Property(x => x.LastUpdate);
        
        builder.HasMany(x => x.PressureMeasurements)
            .WithOne(x => x.User);
        builder.HasMany(x => x.SugarMeasurements)
            .WithOne(x => x.User);
        
        builder.HasIndex(x => x.Email).IsUnique();
    }
}