using Microsoft.EntityFrameworkCore;
using MyJournal.Models;

namespace MyJournal.Data;

/// <summary>
/// Entity Framework Core database context for the journal application
/// </summary>
public class JournalDbContext : DbContext
{
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<Mood> Moods { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<JournalEntrySecondaryMood> JournalEntrySecondaryMoods { get; set; }
    public DbSet<JournalEntryTag> JournalEntryTags { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }

    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // JournalEntry configuration
        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.EntryDate).IsUnique(); // One entry per day
            
            entity.HasOne(e => e.PrimaryMood)
                  .WithMany(m => m.PrimaryMoodEntries)
                  .HasForeignKey(e => e.PrimaryMoodId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.JournalEntries)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // JournalEntrySecondaryMood (junction table)
        modelBuilder.Entity<JournalEntrySecondaryMood>(entity =>
        {
            entity.HasKey(e => new { e.JournalEntryId, e.MoodId });
            
            entity.HasOne(e => e.JournalEntry)
                  .WithMany(j => j.SecondaryMoods)
                  .HasForeignKey(e => e.JournalEntryId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Mood)
                  .WithMany(m => m.SecondaryMoodEntries)
                  .HasForeignKey(e => e.MoodId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // JournalEntryTag (junction table)
        modelBuilder.Entity<JournalEntryTag>(entity =>
        {
            entity.HasKey(e => new { e.JournalEntryId, e.TagId });
            
            entity.HasOne(e => e.JournalEntry)
                  .WithMany(j => j.Tags)
                  .HasForeignKey(e => e.JournalEntryId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Tag)
                  .WithMany(t => t.JournalEntryTags)
                  .HasForeignKey(e => e.TagId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed default moods
        SeedMoods(modelBuilder);

        // Seed default tags
        SeedTags(modelBuilder);

        // Seed default categories
        SeedCategories(modelBuilder);
    }

    private void SeedMoods(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Mood>().HasData(
            // Positive moods
            new Mood { Id = 1, Name = "Happy", Emoji = "😊", Category = MoodCategory.Positive },
            new Mood { Id = 2, Name = "Excited", Emoji = "🤩", Category = MoodCategory.Positive },
            new Mood { Id = 3, Name = "Relaxed", Emoji = "😌", Category = MoodCategory.Positive },
            new Mood { Id = 4, Name = "Grateful", Emoji = "🙏", Category = MoodCategory.Positive },
            new Mood { Id = 5, Name = "Confident", Emoji = "💪", Category = MoodCategory.Positive },
            
            // Neutral moods
            new Mood { Id = 6, Name = "Calm", Emoji = "😐", Category = MoodCategory.Neutral },
            new Mood { Id = 7, Name = "Thoughtful", Emoji = "🤔", Category = MoodCategory.Neutral },
            new Mood { Id = 8, Name = "Curious", Emoji = "🧐", Category = MoodCategory.Neutral },
            new Mood { Id = 9, Name = "Nostalgic", Emoji = "😢", Category = MoodCategory.Neutral },
            new Mood { Id = 10, Name = "Bored", Emoji = "😑", Category = MoodCategory.Neutral },
            
            // Negative moods
            new Mood { Id = 11, Name = "Sad", Emoji = "😔", Category = MoodCategory.Negative },
            new Mood { Id = 12, Name = "Angry", Emoji = "😠", Category = MoodCategory.Negative },
            new Mood { Id = 13, Name = "Stressed", Emoji = "😰", Category = MoodCategory.Negative },
            new Mood { Id = 14, Name = "Lonely", Emoji = "😞", Category = MoodCategory.Negative },
            new Mood { Id = 15, Name = "Anxious", Emoji = "😟", Category = MoodCategory.Negative }
        );
    }

    private void SeedTags(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "Work", IsCustom = false },
            new Tag { Id = 2, Name = "Health", IsCustom = false },
            new Tag { Id = 3, Name = "Travel", IsCustom = false },
            new Tag { Id = 4, Name = "Family", IsCustom = false },
            new Tag { Id = 5, Name = "Friends", IsCustom = false },
            new Tag { Id = 6, Name = "Personal", IsCustom = false },
            new Tag { Id = 7, Name = "Goals", IsCustom = false },
            new Tag { Id = 8, Name = "Learning", IsCustom = false },
            new Tag { Id = 9, Name = "Exercise", IsCustom = false },
            new Tag { Id = 10, Name = "Food", IsCustom = false }
        );
    }

    private void SeedCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Daily Life", Description = "Everyday activities and routines" },
            new Category { Id = 2, Name = "Work & Career", Description = "Professional life and career development" },
            new Category { Id = 3, Name = "Relationships", Description = "Family, friends, and social connections" },
            new Category { Id = 4, Name = "Health & Wellness", Description = "Physical and mental health" },
            new Category { Id = 5, Name = "Dreams & Goals", Description = "Aspirations and future plans" }
        );
    }
}
