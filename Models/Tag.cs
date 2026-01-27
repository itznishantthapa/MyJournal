namespace MyJournal.Models;

/// <summary>
/// Represents a tag that can be applied to journal entries
/// </summary>
public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCustom { get; set; } // false = pre-defined tag
    
    // Navigation property
    public ICollection<JournalEntryTag> JournalEntryTags { get; set; } = new List<JournalEntryTag>();
}
