using MoodSangalo.Data.Models;

namespace MoodSangalo.Services
{
    public interface IJournalService
    {
        Task<JournalEntry?> GetEntryByDateAsync(DateOnly date);
        Task<JournalEntry?> GetEntryByIdAsync(Guid id);
        Task<List<JournalEntry>> GetEntriesAsync(int page = 1, int pageSize = 10);
        Task<int> GetTotalEntriesCountAsync();
        Task<JournalEntry> CreateEntryAsync(JournalEntry entry, List<int> moodIds, int primaryMoodId, List<int> tagIds);
        Task<JournalEntry> UpdateEntryAsync(JournalEntry entry, List<int> moodIds, int primaryMoodId, List<int> tagIds);
        Task DeleteEntryAsync(Guid id);
        Task<bool> HasEntryForDateAsync(DateOnly date);
    }
}
