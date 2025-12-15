namespace MoodSangalo.Services
{
    public enum ExportPeriod
    {
        Daily,
        Weekly,
        Monthly
    }
    public interface IExportService
    {
        Task<byte[]> ExportToPdfAsync(DateOnly startDate, DateOnly endDate, string title);
        Task<byte[]> ExportDailyAsync(DateOnly date);
        Task<byte[]> ExportWeeklyAsync(DateOnly weekStartDate);
        Task<byte[]> ExportMonthlyAsync(int year, int month);
    }
}
