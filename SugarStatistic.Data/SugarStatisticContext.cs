using Microsoft.EntityFrameworkCore;

namespace SugarStatistic.Data;

public class SugarStatisticContext : DbContext
{
    public SugarStatisticContext(DbContextOptions<SugarStatisticContext> options) 
        : base(options)
    {
        Database.EnsureCreated();
    }
    
    
}