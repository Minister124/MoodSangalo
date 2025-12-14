using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Data.Models
{
    public class JournalEntry
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; } // Unique - one entry per day
        public string? Title { get; set; }
        public required string Content { get; set; } // Markdown content
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int WordCount { get; set; }

        // Foreign Keys
        public int? CategoryId { get; set; }

        // Navigation properties
        public Category? Category { get; set; }
        public ICollection<EntryMood> EntryMoods { get; set; } = new List<EntryMood>();
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
