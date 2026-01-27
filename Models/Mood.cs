namespace MyJournal.Models;

/// <summary>
/// Represents a mood that can be assigned to journal entries
/// </summary>
public class Mood
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public MoodCategory Category { get; set; }
    
    // Navigation properties
    public ICollection<JournalEntry> PrimaryMoodEntries { get; set; } = new List<JournalEntry>();
    public ICollection<JournalEntrySecondaryMood> SecondaryMoodEntries { get; set; } = new List<JournalEntrySecondaryMood>();
}
