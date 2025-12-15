using MoodSangalo.Data.Models;
namespace MoodSangalo.Services
{
    public class MoodDistribution
    {
        public int PositiveCount { get; set; }
        public int NeutralCount { get; set; }
        public int NegativeCount { get; set; }
        public int TotalEntries { get; set; }
        public double PositivePercentage => TotalEntries > 0 ? Math.Round((double)PositiveCount / TotalEntries * 100, 1) : 0;
        public double NeutralPercentage => TotalEntries > 0 ? Math.Round((double)NeutralCount / TotalEntries * 100, 1) : 0;
        public double NegativePercentage => TotalEntries > 0 ? Math.Round((double)NegativeCount / TotalEntries * 100, 1) : 0;
    }
    public class TagStats
    {
        public string TagName { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
    public class MoodFrequency
    {
        public string MoodName { get; set; } = string.Empty;
        public string Emoji { get; set; } = string.Empty;
        public int Count { get; set; }
    }
    public class CategoryStats
    {
        public string CategoryName { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
    public interface IAnalyticsService
    {
        Task<MoodDistribution> GetMoodDistributionAsync(DateOnly? startDate = null, DateOnly? endDate = null);
        Task<Mood?> GetMostFrequentMoodAsync(DateOnly? startDate = null, DateOnly? endDate = null);
        Task<List<MoodFrequency>> GetTopMoodsAsync(int count = 5);
        Task<List<TagStats>> GetTagStatsAsync(int topCount = 10);
        Task<List<CategoryStats>> GetCategoryStatsAsync();
        Task<double> GetAverageWordCountAsync(DateOnly? startDate = null, DateOnly? endDate = null);
        Task<Dictionary<DateOnly, int>> GetWordCountTrendAsync(int days = 30);
    }
}