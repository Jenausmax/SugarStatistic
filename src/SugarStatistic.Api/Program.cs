using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SugarStatistic.Api.Middlewares;
using SugarStatistic.Data;
using SugarStatistic.Api.Extensions;

namespace SugarStatistic.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Настройка OpenTelemetry
        ServiceExtensions.AddOpenTelemetry(builder);

        builder.Services.Configure<SugarStatistic.Models.Options.AnomalyThresholdsOptions>(
            builder.Configuration.GetSection(SugarStatistic.Models.Options.AnomalyThresholdsOptions.SectionName));

        builder.Services.AddServices();
        builder.Services.AddDb(builder.Configuration);

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Загружаем все валидные токены из конфигурации при запуске
                var validTokensSection = builder.Configuration.GetSection("ValidTokens");
                var validTokens = validTokensSection.GetChildren()
                    .ToDictionary(x => x.Key, x => x.Value);

                // Логируем количество загруженных токенов
                var logger = builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
                logger.LogInformation("Loaded {Count} valid API tokens", validTokens.Count);

                // Кастомная валидация токена - проверяем по списку ValidTokens
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Headers["Authorization"].ToString();
                        if (!string.IsNullOrEmpty(token) && token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            token = token.Substring("Bearer ".Length).Trim();

                            // Проверяем, есть ли токен в списке разрешенных
                            if (validTokens.Values.Contains(token))
                            {
                                // Находим описание токена для логирования
                                var tokenName = validTokens.FirstOrDefault(x => x.Value == token).Key;

                                // Токен валиден - создаем claims
                                var claims = new List<System.Security.Claims.Claim>
                                {
                                    new(System.Security.Claims.ClaimTypes.NameIdentifier, tokenName),
                                    new("token", token),
                                    new("token_name", tokenName)
                                };
                                var identity = new System.Security.Claims.ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);
                                var principal = new System.Security.Claims.ClaimsPrincipal(identity);
                                context.Principal = principal;
                                context.Success();
                            }
                            else
                            {
                                // Токен не валиден - логируем попытку
                                logger?.LogWarning("Invalid token attempt: {Token}", token[..Math.Min(10, token.Length)] + "...");
                            }
                        }
                        
                        return Task.CompletedTask;
                    }
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = false
                };
            });
        builder.Services.AddAuthorization();

        // Добавление Health Checks
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<SugarStatisticContextBase>();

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

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header. Example: \"Authorization: Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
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
                nameof(SugarStatisticContext) => "PostgresSQL",
                nameof(SugarStatisticSqliteContext) => "SQLite",
                _ => "Unknown"
            };

            logger.LogInformation("Initializing {DatabaseType} database...", databaseType);
            await context.Database.MigrateAsync();
            logger.LogInformation("{DatabaseType} database initialized successfully.", databaseType);
        }

        app.UseMiddleware<BuildVersionMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        // Health Checks endpoints
        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/ready");
        app.MapHealthChecks("/health/live");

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
