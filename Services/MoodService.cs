using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;

namespace MyJournal.Services;

/// <summary>
/// Service for managing moods
/// </summary>
public class MoodService
{
    private readonly JournalDbContext _context;

    public MoodService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all moods
    /// </summary>
    public async Task<List<Mood>> GetAllMoodsAsync()
    {
        return await _context.Moods.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();
    }

    /// <summary>
    /// Get moods by category
    /// </summary>
    public async Task<List<Mood>> GetMoodsByCategoryAsync(MoodCategory category)
    {
        return await _context.Moods
            .Where(m => m.Category == category)
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get a mood by ID
    /// </summary>
    public async Task<Mood?> GetMoodByIdAsync(int id)
    {
        return await _context.Moods.FindAsync(id);
    }

    /// <summary>
    /// Get moods grouped by category
    /// </summary>
    public async Task<Dictionary<MoodCategory, List<Mood>>> GetMoodsGroupedByCategoryAsync()
    {
        var moods = await GetAllMoodsAsync();
        return moods.GroupBy(m => m.Category)
                   .ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>
    /// Initialize default moods if database is empty
    /// </summary>
    public async Task InitializeDefaultMoodsAsync()
    {
        if (await _context.Moods.AnyAsync())
        {
            return; // Already initialized
        }

        var defaultMoods = new List<Mood>
        {
            // Positive moods
            new Mood { Name = "Joyful", Emoji = "😊", Category = MoodCategory.Positive },
            new Mood { Name = "Excited", Emoji = "🤩", Category = MoodCategory.Positive },
            new Mood { Name = "Grateful", Emoji = "🙏", Category = MoodCategory.Positive },
            new Mood { Name = "Content", Emoji = "😌", Category = MoodCategory.Positive },
            new Mood { Name = "Peaceful", Emoji = "😇", Category = MoodCategory.Positive },
            new Mood { Name = "Relaxed", Emoji = "😎", Category = MoodCategory.Positive },
            new Mood { Name = "Energetic", Emoji = "⚡", Category = MoodCategory.Positive },
            new Mood { Name = "Motivated", Emoji = "💪", Category = MoodCategory.Positive },
            new Mood { Name = "Inspired", Emoji = "✨", Category = MoodCategory.Positive },
            
            // Neutral moods
            new Mood { Name = "Calm", Emoji = "😐", Category = MoodCategory.Neutral },
            new Mood { Name = "Balanced", Emoji = "🧘", Category = MoodCategory.Neutral },
            new Mood { Name = "Thoughtful", Emoji = "🤔", Category = MoodCategory.Neutral },
            new Mood { Name = "Curious", Emoji = "🧐", Category = MoodCategory.Neutral },
            
            // Negative moods
            new Mood { Name = "Sad", Emoji = "😢", Category = MoodCategory.Negative },
            new Mood { Name = "Lonely", Emoji = "😔", Category = MoodCategory.Negative },
            new Mood { Name = "Disappointed", Emoji = "😞", Category = MoodCategory.Negative },
            new Mood { Name = "Anxious", Emoji = "😰", Category = MoodCategory.Negative },
            new Mood { Name = "Nervous", Emoji = "😬", Category = MoodCategory.Negative },
            new Mood { Name = "Worried", Emoji = "😟", Category = MoodCategory.Negative },
            new Mood { Name = "Angry", Emoji = "😠", Category = MoodCategory.Negative },
            new Mood { Name = "Frustrated", Emoji = "😤", Category = MoodCategory.Negative },
            new Mood { Name = "Annoyed", Emoji = "😒", Category = MoodCategory.Negative },
            new Mood { Name = "Tired", Emoji = "😴", Category = MoodCategory.Negative },
            new Mood { Name = "Exhausted", Emoji = "😫", Category = MoodCategory.Negative },
            new Mood { Name = "Drained", Emoji = "🥱", Category = MoodCategory.Negative }
        };

        _context.Moods.AddRange(defaultMoods);
        await _context.SaveChangesAsync();
    }
}
