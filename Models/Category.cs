namespace MyJournal.Models;

/// <summary>
/// Represents a category for organizing journal entries
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Navigation property
    public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
}
