using Microsoft.EntityFrameworkCore;
using MoodSangalo.Data.Models;
using System;

namespace MoodSangalo.Data
{
    public class MoodSangaloContext : DbContext
    {
        public MoodSangaloContext(DbContextOptions<MoodSangaloContext> options)
            : base(options)
        {
        }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Mood> Moods { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EntryMood> EntryMoods { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure JournalEntry
            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Date).IsUnique(); // One entry per day
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200);
            });
            // Configure EntryMood (composite key for many-to-many)
            modelBuilder.Entity<EntryMood>(entity =>
            {
                entity.HasKey(em => new { em.JournalEntryId, em.MoodId });

                entity.HasOne(em => em.JournalEntry)
                    .WithMany(je => je.EntryMoods)
                    .HasForeignKey(em => em.JournalEntryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(em => em.Mood)
                    .WithMany(m => m.EntryMoods)
                    .HasForeignKey(em => em.MoodId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            // Configure Mood
            modelBuilder.Entity<Mood>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Emoji).IsRequired().HasMaxLength(10);
            });
            // Configure Tag
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
                entity.HasIndex(t => t.Name).IsUnique();
            });
            // Configure Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
            });
            // Seed initial data
            SeedData(modelBuilder);
        }
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Moods
            var moods = new List<Mood>
            {
                // Positive Moods
                new Mood { Id = 1, Name = "Happy", Category = MoodCategory.Positive, Emoji = "😊" },
                new Mood { Id = 2, Name = "Excited", Category = MoodCategory.Positive, Emoji = "🤩" },
                new Mood { Id = 3, Name = "Relaxed", Category = MoodCategory.Positive, Emoji = "😌" },
                new Mood { Id = 4, Name = "Grateful", Category = MoodCategory.Positive, Emoji = "🙏" },
                new Mood { Id = 5, Name = "Confident", Category = MoodCategory.Positive, Emoji = "😎" },
                
                // Neutral Moods
                new Mood { Id = 6, Name = "Calm", Category = MoodCategory.Neutral, Emoji = "😐" },
                new Mood { Id = 7, Name = "Thoughtful", Category = MoodCategory.Neutral, Emoji = "🤔" },
                new Mood { Id = 8, Name = "Curious", Category = MoodCategory.Neutral, Emoji = "🧐" },
                new Mood { Id = 9, Name = "Nostalgic", Category = MoodCategory.Neutral, Emoji = "🥺" },
                new Mood { Id = 10, Name = "Bored", Category = MoodCategory.Neutral, Emoji = "😑" },
                
                // Negative Moods
                new Mood { Id = 11, Name = "Sad", Category = MoodCategory.Negative, Emoji = "😢" },
                new Mood { Id = 12, Name = "Angry", Category = MoodCategory.Negative, Emoji = "😠" },
                new Mood { Id = 13, Name = "Stressed", Category = MoodCategory.Negative, Emoji = "😰" },
                new Mood { Id = 14, Name = "Lonely", Category = MoodCategory.Negative, Emoji = "😔" },
                new Mood { Id = 15, Name = "Anxious", Category = MoodCategory.Negative, Emoji = "😟" }
            };
            modelBuilder.Entity<Mood>().HasData(moods);
            // Seed Pre-built Tags
            var tags = new List<Tag>
            {
                new Tag { Id = 1, Name = "Work", IsPrebuilt = true, Color = "#3b82f6" },
                new Tag { Id = 2, Name = "Career", IsPrebuilt = true, Color = "#8b5cf6" },
                new Tag { Id = 3, Name = "Studies", IsPrebuilt = true, Color = "#06b6d4" },
                new Tag { Id = 4, Name = "Family", IsPrebuilt = true, Color = "#f59e0b" },
                new Tag { Id = 5, Name = "Friends", IsPrebuilt = true, Color = "#10b981" },
                new Tag { Id = 6, Name = "Relationships", IsPrebuilt = true, Color = "#ec4899" },
                new Tag { Id = 7, Name = "Health", IsPrebuilt = true, Color = "#ef4444" },
                new Tag { Id = 8, Name = "Fitness", IsPrebuilt = true, Color = "#f97316" },
                new Tag { Id = 9, Name = "Personal Growth", IsPrebuilt = true, Color = "#84cc16" },
                new Tag { Id = 10, Name = "Self-care", IsPrebuilt = true, Color = "#a855f7" },
                new Tag { Id = 11, Name = "Hobbies", IsPrebuilt = true, Color = "#14b8a6" },
                new Tag { Id = 12, Name = "Travel", IsPrebuilt = true, Color = "#0ea5e9" },
                new Tag { Id = 13, Name = "Nature", IsPrebuilt = true, Color = "#22c55e" },
                new Tag { Id = 14, Name = "Finance", IsPrebuilt = true, Color = "#eab308" },
                new Tag { Id = 15, Name = "Spirituality", IsPrebuilt = true, Color = "#c084fc" }
            };
            modelBuilder.Entity<Tag>().HasData(tags);
            // Seed Categories
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Personal", Icon = "person" },
                new Category { Id = 2, Name = "Work", Icon = "briefcase" },
                new Category { Id = 3, Name = "Travel", Icon = "airplane" },
                new Category { Id = 4, Name = "Health", Icon = "heart" },
                new Category { Id = 5, Name = "Learning", Icon = "book" }
            };
            modelBuilder.Entity<Category>().HasData(categories);
        }
    }
}
