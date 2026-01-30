namespace SugarStatistic.Migrator;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //var context = Servi //builder.Services.BuildServiceProvider();
        
        var app = builder.Build();

        app.MapGet("ping", () => "pong");

        app.Run();
    }
}