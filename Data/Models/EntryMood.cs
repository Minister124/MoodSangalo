using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoodSangalo.Data.Models
{
    public class EntryMood
    {
        public Guid JournalEntryId { get; set; }
        public int MoodId { get; set; }
        public bool IsPrimary { get; set; } // True for primary mood, false for secondary

        // Navigation properties
        public JournalEntry JournalEntry { get; set; } = null!;
        public Mood Mood { get; set; } = null!;
    }
}
