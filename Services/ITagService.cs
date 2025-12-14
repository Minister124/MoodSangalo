using MoodSangalo.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Services
{
    public interface ITagService
    {
        Task<List<Tag>> GetAllTagsAsync();
        Task<List<Tag>> GetPrebuiltTagsAsync();
        Task<Tag> CreateCustomTagAsync(string name, string color);
        Task<Tag?> GetTagByIdAsync(int id);
        Task DeleteCustomTagAsync(int id);
    }
}
