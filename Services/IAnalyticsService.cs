using MoodSangalo.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Services
{
    public class MoodDistribution
    {
        public int PositiveCount { get; set; }
        public int NeutralCount { get; set; }
        public int NegativeCount { get; set; }
        public double PositivePercentage { get; set; }
        public double NeutralPercentage { get; set; }
        public double NegativePercentage { get; set; }
    }
    public class TagStats
    {
        public required string TagName { get; set; }
        public int Count { get; set; }
        public required string Color { get; set; }
    }
    public interface IAnalyticsService
    {
        Task<MoodDistribution> GetMoodDistributionAsync(DateOnly? startDate = null, DateOnly? endDate = null);
        Task<Mood?> GetMostFrequentMoodAsync(DateOnly? startDate = null, DateOnly? endDate = null);
        Task<List<TagStats>> GetMostUsedTagsAsync(int topCount = 10, DateOnly? startDate = null, DateOnly? endDate = null);
        Task<Dictionary<DateOnly, int>> GetWordCountTrendsAsync(DateOnly startDate, DateOnly endDate);
        Task<double> GetAverageWordCountAsync(DateOnly? startDate = null, DateOnly? endDate = null);
    }
}
