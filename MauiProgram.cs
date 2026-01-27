using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyJournal.Data;
using MyJournal.Services;

namespace MyJournal;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Configure SQLite Database
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyJournal");
        Directory.CreateDirectory(dbPath);
        var dbFile = Path.Combine(dbPath, "journal.db");

        builder.Services.AddDbContext<JournalDbContext>(options =>
            options.UseSqlite($"Data Source={dbFile}"));

        // Register application services
        builder.Services.AddScoped<JournalService>();
        builder.Services.AddScoped<MoodService>();
        builder.Services.AddScoped<TagService>();
        builder.Services.AddScoped<CategoryService>();
        builder.Services.AddScoped<AnalyticsService>();
        builder.Services.AddScoped<ExportService>();
        builder.Services.AddScoped<AuthService>();

        return builder.Build();
    }
}
