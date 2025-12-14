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
                    PositivePercentage = 0,
                    NeutralPercentage = 0,
                    NegativePercentage = 0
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
                PositivePercentage = Math.Round((double)positiveCount / total * 100, 1),
                NeutralPercentage = Math.Round((double)neutralCount / total * 100, 1),
                NegativePercentage = Math.Round((double)negativeCount / total * 100, 1)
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
                    Color = g.Key.Color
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
    }
}