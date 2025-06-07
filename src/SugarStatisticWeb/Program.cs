using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;

namespace SugarStatisticWeb;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        var connectionString = builder.Configuration.GetConnectionString("Postgres");
        builder.Services.AddDbContext<SugarStatisticContext>(
            options => options.UseNpgsql(connectionString, 
                optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));
        builder.Services.AddControllers();
        
        var app = builder.Build();

        app.MapControllers();

        app.Run();
    }
}