using Microsoft.EntityFrameworkCore;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Data;

public class SugarStatisticContext : DbContext
{
    public SugarStatisticContext(DbContextOptions<SugarStatisticContext> options) 
        : base(options)
    {
        Database.EnsureCreated();
    }
    
    public DbSet<Measurement> Measurements { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
}