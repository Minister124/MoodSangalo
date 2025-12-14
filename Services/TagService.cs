using MoodSangalo.Data;
using MoodSangalo.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MoodSangalo.Services
{
    public class TagService : ITagService
    {
        private readonly MoodSangaloContext _context;
        public TagService(MoodSangaloContext context)
        {
            _context = context;
        }
        public async Task<List<Tag>> GetAllTagsAsync()
        {
            return await _context.Tags
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
        public async Task<List<Tag>> GetPrebuiltTagsAsync()
        {
            return await _context.Tags
                .Where(t => t.IsPrebuilt)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
        public async Task<Tag> CreateCustomTagAsync(string name, string color)
        {
            // Check if tag already exists
            var existing = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());

            if (existing != null)
            {
                return existing;
            }
            var tag = new Tag
            {
                Name = name,
                IsPrebuilt = false,
                Color = color
            };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }
        public async Task<Tag?> GetTagByIdAsync(int id)
        {
            return await _context.Tags.FindAsync(id);
        }
        public async Task DeleteCustomTagAsync(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag != null && !tag.IsPrebuilt)
            {
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();
            }
        }
    }
}
