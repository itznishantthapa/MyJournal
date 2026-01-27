namespace MyJournal.Models;

/// <summary>
/// Stores user preferences and security settings
/// </summary>
public class UserSettings
{
    public int Id { get; set; }
    
    /// <summary>
    /// PIN code for app security (stored as hash)
    /// </summary>
    public string? PinHash { get; set; }
    
    /// <summary>
    /// Whether dark theme is enabled
    /// </summary>
    public bool IsDarkTheme { get; set; }
    
    /// <summary>
    /// Whether PIN protection is enabled
    /// </summary>
    public bool IsPinEnabled { get; set; }
    
    /// <summary>
    /// Date when user first used the app (for streak calculation)
    /// </summary>
    public DateTime FirstUseDate { get; set; }
}
