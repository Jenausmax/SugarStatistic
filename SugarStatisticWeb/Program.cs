using Microsoft.EntityFrameworkCore;
using SugarStatistic.Data;

namespace SugarStatisticWeb;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<SugarStatisticContext>(config => config.UseNpgsql(connectionString));
        builder.Services.AddControllers();
        
        var app = builder.Build();

        app.MapControllers();

        app.Run();
    }
}