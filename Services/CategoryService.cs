using MoodSangalo.Data;
using MoodSangalo.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MoodSangalo.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly MoodSangaloContext _context;
        public CategoryService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }
    }
}
