using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Data.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsPrebuilt { get; set; }
        public string Color { get; set; } = "#3b82f6"; // Default blue color

        // Navigation properties
        public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
    }
}
