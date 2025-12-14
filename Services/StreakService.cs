using Microsoft.EntityFrameworkCore;
using MoodSangalo.Data;

namespace MoodSangalo.Services
{
    public class StreakService : IStreakService
    {
        private readonly MoodSangaloContext _context;
        public StreakService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<int> GetCurrentStreakAsync()
        {
            var allDates = await _context.JournalEntries
                .OrderByDescending(e => e.Date)
                .Select(e => e.Date)
                .ToListAsync();
            if (!allDates.Any())
                return 0;
            var today = DateOnly.FromDateTime(DateTime.Now);
            var currentStreak = 0;
            var checkDate = today;
            // Check if there's an entry for today or yesterday
            if (!allDates.Contains(today) && !allDates.Contains(today.AddDays(-1)))
                return 0;
            // Count backwards from today
            while (allDates.Contains(checkDate))
            {
                currentStreak++;
                checkDate = checkDate.AddDays(-1);
            }
            return currentStreak;
        }
        public async Task<int> GetLongestStreakAsync()
        {
            var allDates = await _context.JournalEntries
                .OrderBy(e => e.Date)
                .Select(e => e.Date)
                .ToListAsync();
            if (!allDates.Any())
                return 0;
            int longestStreak = 1;
            int currentStreak = 1;
            for (int i = 1; i < allDates.Count; i++)
            {
                // Check if dates are consecutive
                if (allDates[i].AddDays(-1) == allDates[i - 1])
                {
                    currentStreak++;
                }
                else
                {
                    longestStreak = Math.Max(longestStreak, currentStreak);
                    currentStreak = 1;
                }
            }
            return Math.Max(longestStreak, currentStreak);
        }
        public async Task<List<DateOnly>> GetMissedDaysAsync(DateOnly startDate, DateOnly endDate)
        {
            var entriesInRange = await _context.JournalEntries
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .Select(e => e.Date)
                .ToListAsync();
            var missedDays = new List<DateOnly>();
            var currentDate = startDate;
            while (currentDate <= endDate)
            {
                if (!entriesInRange.Contains(currentDate))
                {
                    missedDays.Add(currentDate);
                }
                currentDate = currentDate.AddDays(1);
            }
            return missedDays;
        }
    }
}
