using Microsoft.EntityFrameworkCore;
using MoodSangalo.Data;
using MoodSangalo.Data.Models;


namespace MoodSangalo.Services
{
    public class SearchService : ISearchService
    {
        private readonly MoodSangaloContext _context;
        public SearchService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<List<JournalEntry>> SearchEntriesAsync(
            SearchFilters filters,
            int page = 1,
            int pageSize = 10)
        {
            var query = BuildFilteredQuery(filters);
            return await query
                .OrderByDescending(e => e.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<int> GetSearchResultsCountAsync(SearchFilters filters)
        {
            var query = BuildFilteredQuery(filters);
            return await query.CountAsync();
        }
        private IQueryable<JournalEntry> BuildFilteredQuery(SearchFilters filters)
        {
            var query = _context.JournalEntries
                .Include(e => e.Category)
                .Include(e => e.EntryMoods)
                    .ThenInclude(em => em.Mood)
                .Include(e => e.Tags)
                .AsQueryable();
            // Full-text search in title and content
            if (!string.IsNullOrWhiteSpace(filters.SearchText))
            {
                var searchLower = filters.SearchText.ToLower();
                query = query.Where(e =>
                    (e.Title != null && e.Title.ToLower().Contains(searchLower)) ||
                    e.Content.ToLower().Contains(searchLower));
            }
            // Date range filter
            if (filters.StartDate.HasValue)
                query = query.Where(e => e.Date >= filters.StartDate.Value);
            if (filters.EndDate.HasValue)
                query = query.Where(e => e.Date <= filters.EndDate.Value);
            // Mood filter
            if (filters.MoodIds != null && filters.MoodIds.Any())
            {
                query = query.Where(e => e.EntryMoods.Any(em => filters.MoodIds.Contains(em.MoodId)));
            }
            // Tag filter
            if (filters.TagIds != null && filters.TagIds.Any())
            {
                query = query.Where(e => e.Tags.Any(t => filters.TagIds.Contains(t.Id)));
            }
            // Category filter
            if (filters.CategoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == filters.CategoryId.Value);
            }
            return query;
        }
    }
}