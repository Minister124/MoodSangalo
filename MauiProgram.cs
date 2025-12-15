using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MoodSangalo.Data;
using MoodSangalo.Services;

namespace MoodSangalo
{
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
                    fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
                });

            builder.Services.AddMauiBlazorWebView();

            // Configure Database
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "moodsangalo.db");

            var dataDir = Path.GetDirectoryName(dbPath);

            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir!);
            }
            builder.Services.AddDbContext<MoodSangaloContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Register Database Service
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddScoped<IJournalService, JournalService>();
            builder.Services.AddScoped<IMoodService, MoodService>();
            builder.Services.AddScoped<ITagService, TagService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IStreakService, StreakService>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<ISearchService, SearchService>();
            builder.Services.AddSingleton<ISecurityService, SecurityService>();
            builder.Services.AddScoped<IExportService, ExportService>();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Initialize database on startup
            Task.Run(async () =>
            {
                using var scope = app.Services.CreateScope();
                var dbService = scope.ServiceProvider.GetRequiredService<DatabaseService>();
                await dbService.InitializeDatabaseAsync();
            }).GetAwaiter().GetResult();

            return app;
        }
    }
}
