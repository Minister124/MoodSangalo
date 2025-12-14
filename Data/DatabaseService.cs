using Microsoft.EntityFrameworkCore;

namespace MoodSangalo.Data
{
    public class DatabaseService
    {
        private readonly MoodSangaloContext _context;
        public DatabaseService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task InitializeDatabaseAsync()
        {
            try
            {
                // Ensure database is created
                await _context.Database.EnsureCreatedAsync();

                // Apply any pending migrations
                var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await _context.Database.MigrateAsync();
                }
            }
            catch (Exception ex)
            {
                // Log error (we'll add proper logging later)
                Console.WriteLine($"Error initializing database: {ex.Message}");
                throw;
            }
        }
        public string GetDatabasePath()
        {
            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "moodsangalo.db"
            );
        }
    }
}
