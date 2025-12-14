namespace MoodSangalo.Data.Models
{
    public enum MoodCategory
    {
        Positive,
        Neutral,
        Negative
    }
    public class Mood
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public MoodCategory Category { get; set; }
        public required string Emoji { get; set; }

        // Navigation properties
        public ICollection<EntryMood> EntryMoods { get; set; } = new List<EntryMood>();
    }
}
