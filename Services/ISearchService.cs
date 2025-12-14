using MoodSangalo.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Services
{
    public class SearchFilters
    {
        public string? SearchText { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public List<int>? MoodIds { get; set; }
        public List<int>? TagIds { get; set; }
        public int? CategoryId { get; set; }
    }
    public interface ISearchService
    {
        Task<List<JournalEntry>> SearchEntriesAsync(SearchFilters filters, int page = 1, int pageSize = 10);
        Task<int> GetSearchResultsCountAsync(SearchFilters filters);
    }
}
