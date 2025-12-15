using Microsoft.EntityFrameworkCore;
using MoodSangalo.Data;
using MoodSangalo.Data.Models;


namespace MoodSangalo.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly MoodSangaloContext _context;
        public AnalyticsService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<MoodDistribution> GetMoodDistributionAsync(
            DateOnly? startDate = null,
            DateOnly? endDate = null)
        {
            var query = _context.EntryMoods
                .Include(em => em.Mood)
                .Include(em => em.JournalEntry)
                .Where(em => em.IsPrimary);
            if (startDate.HasValue)
                query = query.Where(em => em.JournalEntry.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(em => em.JournalEntry.Date <= endDate.Value);
            var moods = await query.ToListAsync();
            var total = moods.Count;
            if (total == 0)
            {
                return new MoodDistribution
                {
                    PositiveCount = 0,
                    NeutralCount = 0,
                    NegativeCount = 0,
                    TotalEntries = 0
                };
            }
            var positiveCount = moods.Count(m => m.Mood.Category == MoodCategory.Positive);
            var neutralCount = moods.Count(m => m.Mood.Category == MoodCategory.Neutral);
            var negativeCount = moods.Count(m => m.Mood.Category == MoodCategory.Negative);
            return new MoodDistribution
            {
                PositiveCount = positiveCount,
                NeutralCount = neutralCount,
                NegativeCount = negativeCount,
                TotalEntries = total
            };
        }
        public async Task<Mood?> GetMostFrequentMoodAsync(
            DateOnly? startDate = null,
            DateOnly? endDate = null)
        {
            var query = _context.EntryMoods
                .Include(em => em.Mood)
                .Include(em => em.JournalEntry)
                .Where(em => em.IsPrimary);
            if (startDate.HasValue)
                query = query.Where(em => em.JournalEntry.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(em => em.JournalEntry.Date <= endDate.Value);
            var moodGroup = await query
                .GroupBy(em => em.MoodId)
                .Select(g => new { MoodId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefaultAsync();
            if (moodGroup == null)
                return null;
            return await _context.Moods.FindAsync(moodGroup.MoodId);
        }
        public async Task<List<TagStats>> GetMostUsedTagsAsync(
            int topCount = 10,
            DateOnly? startDate = null,
            DateOnly? endDate = null)
        {
            var query = _context.JournalEntries
                .Include(je => je.Tags)
                .AsQueryable();
            if (startDate.HasValue)
                query = query.Where(je => je.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(je => je.Date <= endDate.Value);
            var entries = await query.ToListAsync();

            var tagStats = entries
                .SelectMany(e => e.Tags)
                .GroupBy(t => new { t.Id, t.Name, t.Color })
                .Select(g => new TagStats
                {
                    TagName = g.Key.Name,
                    Count = g.Count(),
                    Percentage = 0 
                })
                .OrderByDescending(ts => ts.Count)
                .Take(topCount)
                .ToList();
            return tagStats;
        }
        public async Task<Dictionary<DateOnly, int>> GetWordCountTrendsAsync(
            DateOnly startDate,
            DateOnly endDate)
        {
            var entries = await _context.JournalEntries
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .OrderBy(e => e.Date)
                .Select(e => new { e.Date, e.WordCount })
                .ToListAsync();
            return entries.ToDictionary(e => e.Date, e => e.WordCount);
        }
        public async Task<double> GetAverageWordCountAsync(
            DateOnly? startDate = null,
            DateOnly? endDate = null)
        {
            var query = _context.JournalEntries.AsQueryable();
            if (startDate.HasValue)
                query = query.Where(e => e.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(e => e.Date <= endDate.Value);
            var count = await query.CountAsync();
            if (count == 0)
                return 0;
            var totalWords = await query.SumAsync(e => e.WordCount);
            return Math.Round((double)totalWords / count, 1);
        }

        public async Task<List<MoodFrequency>> GetTopMoodsAsync(int count = 5)
        {
            var topMoods = await _context.EntryMoods
                .Include(em => em.Mood)
                .GroupBy(em => em.Mood)
                .Select(g => new MoodFrequency
                {
                    MoodName = g.Key.Name,
                    Emoji = g.Key.Emoji,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToListAsync();
            return topMoods;
        }
        public async Task<List<CategoryStats>> GetCategoryStatsAsync()
        {
            var totalEntries = await _context.JournalEntries.CountAsync();
            var stats = await _context.JournalEntries
                .Include(e => e.Category)
                .Where(e => e.CategoryId.HasValue)
                .GroupBy(e => e.Category)
                .Select(g => new CategoryStats
                {
                    CategoryName = g.Key!.Name,
                    Icon = g.Key.Icon,
                    Count = g.Count(),
                    Percentage = totalEntries > 0 ? Math.Round((double)g.Count() / totalEntries * 100, 1) : 0
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();
            return stats;
        }
        public async Task<List<TagStats>> GetTagStatsAsync(int topCount = 10)
        {
            return await GetMostUsedTagsAsync(topCount);
        }

        public async Task<Dictionary<DateOnly, int>> GetWordCountTrendAsync(int days = 30)
        {
            var endDate = DateOnly.FromDateTime(DateTime.Today);
            var startDate = endDate.AddDays(-days + 1);
            return await GetWordCountTrendsAsync(startDate, endDate);
        }
    }
}