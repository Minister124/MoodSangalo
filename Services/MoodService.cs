using MoodSangalo.Data;
using MoodSangalo.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MoodSangalo.Services
{
    public class MoodService : IMoodService
    {
        private readonly MoodSangaloContext _context;
        public MoodService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<List<Mood>> GetAllMoodsAsync()
        {
            return await _context.Moods
                .OrderBy(m => m.Category)
                .ThenBy(m => m.Name)
                .ToListAsync();
        }
        public async Task<List<Mood>> GetMoodsByCategoryAsync(MoodCategory category)
        {
            return await _context.Moods
                .Where(m => m.Category == category)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }
        public async Task<Mood?> GetMoodByIdAsync(int id)
        {
            return await _context.Moods.FindAsync(id);
        }
    }
}
