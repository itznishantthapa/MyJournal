using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;
using System.Security.Cryptography;
using System.Text;

namespace MyJournal.Services;

/// <summary>
/// Service for authentication and user settings
/// </summary>
public class AuthService
{
    private readonly JournalDbContext _context;
    private bool _isAuthenticated = false;

    public bool IsAuthenticated => _isAuthenticated;

    public AuthService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get or create user settings
    /// </summary>
    public async Task<UserSettings> GetUserSettingsAsync()
    {
        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new UserSettings
            {
                IsDarkTheme = false,
                IsPinEnabled = false,
                FirstUseDate = DateTime.Now
            };
            _context.UserSettings.Add(settings);
            await _context.SaveChangesAsync();
        }
        return settings;
    }

    /// <summary>
    /// Check if PIN is enabled
    /// </summary>
    public async Task<bool> IsPinEnabledAsync()
    {
        var settings = await GetUserSettingsAsync();
        return settings.IsPinEnabled && !string.IsNullOrEmpty(settings.PinHash);
    }

    /// <summary>
    /// Verify PIN
    /// </summary>
    public async Task<bool> VerifyPinAsync(string pin)
    {
        var settings = await GetUserSettingsAsync();
        if (!settings.IsPinEnabled || string.IsNullOrEmpty(settings.PinHash))
        {
            _isAuthenticated = true;
            return true;
        }

        var pinHash = HashPin(pin);
        _isAuthenticated = settings.PinHash == pinHash;
        return _isAuthenticated;
    }

    /// <summary>
    /// Set PIN
    /// </summary>
    public async Task SetPinAsync(string pin)
    {
        var settings = await GetUserSettingsAsync();
        settings.PinHash = HashPin(pin);
        settings.IsPinEnabled = true;
        await _context.SaveChangesAsync();
        _isAuthenticated = true;
    }

    /// <summary>
    /// Remove PIN
    /// </summary>
    public async Task RemovePinAsync()
    {
        var settings = await GetUserSettingsAsync();
        settings.PinHash = null;
        settings.IsPinEnabled = false;
        await _context.SaveChangesAsync();
        _isAuthenticated = true;
    }

    /// <summary>
    /// Set theme preference
    /// </summary>
    public async Task SetThemeAsync(bool isDark)
    {
        var settings = await GetUserSettingsAsync();
        settings.IsDarkTheme = isDark;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Get theme preference
    /// </summary>
    public async Task<bool> IsDarkThemeAsync()
    {
        var settings = await GetUserSettingsAsync();
        return settings.IsDarkTheme;
    }

    /// <summary>
    /// Logout (clear authentication state)
    /// </summary>
    public void Logout()
    {
        _isAuthenticated = false;
    }

    /// <summary>
    /// Auto-login if no PIN is set
    /// </summary>
    public async Task<bool> TryAutoLoginAsync()
    {
        if (!await IsPinEnabledAsync())
        {
            _isAuthenticated = true;
            return true;
        }
        return false;
    }

    private string HashPin(string pin)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin + "MyJournalSalt"));
        return Convert.ToBase64String(bytes);
    }
}
