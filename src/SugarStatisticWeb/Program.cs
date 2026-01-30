using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SugarStatistic.Data;
using SugarStatisticWeb.Extensions;

namespace SugarStatisticWeb;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddServices();
        builder.Services.AddDb(builder.Configuration);

        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options => options.LoginPath = "/login");
        builder.Services.AddAuthorization();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "SugarStatistic API",
                Description = "An ASP.NET Core Web API for managing SugarStatistic items",
            });
        });

        builder.Services.AddMapper();

        var app = builder.Build();

        // Инициализация базы данных перед запуском приложения
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<SugarStatisticContextBase>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var contextType = context.GetType().Name;
            var databaseType = contextType switch
            {
                nameof(SugarStatisticContext) => "PostgreSQL",
                nameof(SugarStatisticSqliteContext) => "SQLite",
                _ => "Unknown"
            };

            logger.LogInformation("Initializing {DatabaseType} database...", databaseType);
            await context.Database.MigrateAsync();
            logger.LogInformation("{DatabaseType} database initialized successfully.", databaseType);
        }

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI(swaggerUiOptions =>
        {
            swaggerUiOptions.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            swaggerUiOptions.RoutePrefix = string.Empty;
        });
        app.MapControllers();

        app.Run();
    }
}
