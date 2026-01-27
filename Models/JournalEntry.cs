namespace MyJournal.Models;

/// <summary>
/// Represents a single journal entry (one per day maximum)
/// </summary>
public class JournalEntry
{
    public int Id { get; set; }
    
    /// <summary>
    /// The date of the entry - only one entry allowed per day
    /// </summary>
    public DateOnly EntryDate { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Content in Markdown format
    /// </summary>
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// System-generated timestamp when entry was created
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// System-generated timestamp when entry was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// Word count for analytics
    /// </summary>
    public int WordCount { get; set; }
    
    // Primary Mood (required)
    public int PrimaryMoodId { get; set; }
    public Mood PrimaryMood { get; set; } = null!;
    
    // Secondary Moods (up to 2)
    public ICollection<JournalEntrySecondaryMood> SecondaryMoods { get; set; } = new List<JournalEntrySecondaryMood>();
    
    // Tags
    public ICollection<JournalEntryTag> Tags { get; set; } = new List<JournalEntryTag>();
    
    // Category (optional)
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
