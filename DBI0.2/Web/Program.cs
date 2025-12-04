using DBI0_2_Web.Models;

namespace DBI0_2_Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        builder.Services.AddSingleton<MongoContext>();
        builder.Services.AddControllers();

        var app = builder.Build();

        // WICHTIG: Diese Zeile ganz nach oben (vor allem anderen!)
        app.UseCors("AllowAll");

        // Setze home.html als Standard-Startseite
        var defaultFilesOptions = new DefaultFilesOptions();
        defaultFilesOptions.DefaultFileNames.Clear();
        defaultFilesOptions.DefaultFileNames.Add("home.html");
        app.UseDefaultFiles(defaultFilesOptions);

        app.UseStaticFiles();

        // API-Endpunkte
        app.MapControllers();

        // SPA Fallback
        app.MapFallbackToFile("index.html");

        app.Run();
    }
}

