

namespace MoodSangalo.Services
{
    public interface IStreakService
    {
        Task<int> GetCurrentStreakAsync();
        Task<int> GetLongestStreakAsync();
        Task<List<DateOnly>> GetMissedDaysAsync(DateOnly startDate, DateOnly endDate);
    }
}
