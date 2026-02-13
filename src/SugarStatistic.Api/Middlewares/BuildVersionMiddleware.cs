using System.Reflection;

namespace SugarStatistic.Api.Middlewares;

/// <summary>
/// Middleware для добавления версии сборки в заголовки ответа.
/// </summary>
public class BuildVersionMiddleware(RequestDelegate next)
{
    private static readonly string Version = (typeof(BuildVersionMiddleware)
        .Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
        .InformationalVersion ?? "unknown")
        .Split('+')[0];

    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Build-Version"] = Version;
            return Task.CompletedTask;
        });

        return next(context);
    }
}
