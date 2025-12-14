using MoodSangalo.Data;
using MoodSangalo.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MoodSangalo.Services
{
    public class JournalService : IJournalService
    {
        private readonly MoodSangaloContext _context;
        public JournalService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<JournalEntry?> GetEntryByDateAsync(DateOnly date)
        {
            return await _context.JournalEntries
                .Include(e => e.Category)
                .Include(e => e.EntryMoods)
                    .ThenInclude(em => em.Mood)
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Date == date);
        }
        public async Task<JournalEntry?> GetEntryByIdAsync(Guid id)
        {
            return await _context.JournalEntries
                .Include(e => e.Category)
                .Include(e => e.EntryMoods)
                    .ThenInclude(em => em.Mood)
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Id == id);
        }
        public async Task<List<JournalEntry>> GetEntriesAsync(int page = 1, int pageSize = 10)
        {
            return await _context.JournalEntries
                .Include(e => e.Category)
                .Include(e => e.EntryMoods)
                    .ThenInclude(em => em.Mood)
                .Include(e => e.Tags)
                .OrderByDescending(e => e.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<int> GetTotalEntriesCountAsync()
        {
            return await _context.JournalEntries.CountAsync();
        }
        public async Task<bool> HasEntryForDateAsync(DateOnly date)
        {
            return await _context.JournalEntries.AnyAsync(e => e.Date == date);
        }
        public async Task<JournalEntry> CreateEntryAsync(
            JournalEntry entry,
            List<int> moodIds,
            int primaryMoodId,
            List<int> tagIds)
        {
            if (await HasEntryForDateAsync(entry.Date))
            {
                throw new InvalidOperationException($"An entry already exists for {entry.Date}");
            }
            // Calculate word count
            entry.WordCount = CountWords(entry.Content);

            // Set timestamps
            entry.CreatedAt = DateTime.UtcNow;
            entry.UpdatedAt = DateTime.UtcNow;
            // Add entry
            _context.JournalEntries.Add(entry);
            // Add moods
            foreach (var moodId in moodIds)
            {
                var entryMood = new EntryMood
                {
                    JournalEntryId = entry.Id,
                    MoodId = moodId,
                    IsPrimary = moodId == primaryMoodId
                };
                _context.EntryMoods.Add(entryMood);
            }
            // Add tags
            var tags = await _context.Tags.Where(t => tagIds.Contains(t.Id)).ToListAsync();
            foreach (var tag in tags)
            {
                entry.Tags.Add(tag);
            }
            await _context.SaveChangesAsync();
            return entry;
        }
        public async Task<JournalEntry> UpdateEntryAsync(
            JournalEntry entry,
            List<int> moodIds,
            int primaryMoodId,
            List<int> tagIds)
        {
            var existingEntry = await _context.JournalEntries
                .Include(e => e.EntryMoods)
                .Include(e => e.Tags)
                .FirstOrDefaultAsync(e => e.Id == entry.Id);
            if (existingEntry == null)
            {
                throw new InvalidOperationException("Entry not found");
            }
            // Update properties
            existingEntry.Title = entry.Title;
            existingEntry.Content = entry.Content;
            existingEntry.WordCount = CountWords(entry.Content);
            existingEntry.CategoryId = entry.CategoryId;
            existingEntry.UpdatedAt = DateTime.UtcNow;
            // Update moods - remove existing and add new
            _context.EntryMoods.RemoveRange(existingEntry.EntryMoods);
            foreach (var moodId in moodIds)
            {
                var entryMood = new EntryMood
                {
                    JournalEntryId = existingEntry.Id,
                    MoodId = moodId,
                    IsPrimary = moodId == primaryMoodId
                };
                _context.EntryMoods.Add(entryMood);
            }
            // Update tags
            existingEntry.Tags.Clear();
            var tags = await _context.Tags.Where(t => tagIds.Contains(t.Id)).ToListAsync();
            foreach (var tag in tags)
            {
                existingEntry.Tags.Add(tag);
            }
            await _context.SaveChangesAsync();
            return existingEntry;
        }
        public async Task DeleteEntryAsync(Guid id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry != null)
            {
                _context.JournalEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
        }
        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;
            return text.Split(new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
