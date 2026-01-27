namespace MyJournal.Models;

/// <summary>
/// Junction table for many-to-many relationship between JournalEntry and secondary Moods
/// </summary>
public class JournalEntrySecondaryMood
{
    public int JournalEntryId { get; set; }
    public JournalEntry JournalEntry { get; set; } = null!;
    
    public int MoodId { get; set; }
    public Mood Mood { get; set; } = null!;
}
