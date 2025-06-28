using System.Reflection;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SugarStatistic.Core.Services;
using SugarStatistic.Data;
using SugarStatistic.Models.Interfaces;

namespace SugarStatisticWeb;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddScoped<IUserService, UserService>();

        var connectionString = builder.Configuration.GetConnectionString("Postgres");
        builder.Services.AddDbContext<SugarStatisticContext>(
            options => options.UseNpgsql(connectionString,
                optionsBuilder => optionsBuilder.MigrationsAssembly("SugarStatistic.Migration")));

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

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI(swaggerUiOptions => // UseSwaggerUI is called only in Development.
        {
            swaggerUiOptions.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            swaggerUiOptions.RoutePrefix = string.Empty;
        });
        app.MapControllers();

        app.Run();
    }
}