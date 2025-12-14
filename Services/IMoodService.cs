using MoodSangalo.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Services
{
    public interface IMoodService
    {
        Task<List<Mood>> GetAllMoodsAsync();
        Task<List<Mood>> GetMoodsByCategoryAsync(MoodCategory category);
        Task<Mood?> GetMoodByIdAsync(int id);
    }
}
