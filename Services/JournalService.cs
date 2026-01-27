using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;

namespace MyJournal.Services;

/// <summary>
/// Service for managing journal entries (CRUD operations)
/// </summary>
public class JournalService
{
    private readonly JournalDbContext _context;

    public JournalService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all journal entries with related data
    /// </summary>
    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMoods).ThenInclude(sm => sm.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Include(e => e.Category)
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get paginated journal entries
    /// </summary>
    public async Task<(List<JournalEntry> Entries, int TotalCount)> GetPaginatedEntriesAsync(
        int page, int pageSize, string? searchTerm = null, 
        int? moodId = null, int? tagId = null,
        DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMoods).ThenInclude(sm => sm.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Include(e => e.Category)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(e => 
                e.Title.ToLower().Contains(searchTerm) || 
                e.Content.ToLower().Contains(searchTerm));
        }

        // Apply mood filter
        if (moodId.HasValue)
        {
            query = query.Where(e => 
                e.PrimaryMoodId == moodId || 
                e.SecondaryMoods.Any(sm => sm.MoodId == moodId));
        }

        // Apply tag filter
        if (tagId.HasValue)
        {
            query = query.Where(e => e.Tags.Any(t => t.TagId == tagId));
        }

        // Apply date range filter
        if (startDate.HasValue)
        {
            query = query.Where(e => e.EntryDate >= startDate.Value);
        }
        if (endDate.HasValue)
        {
            query = query.Where(e => e.EntryDate <= endDate.Value);
        }

        var totalCount = await query.CountAsync();

        var entries = await query
            .OrderByDescending(e => e.EntryDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (entries, totalCount);
    }

    /// <summary>
    /// Get a journal entry by ID
    /// </summary>
    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMoods).ThenInclude(sm => sm.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <summary>
    /// Get a journal entry by date
    /// </summary>
    public async Task<JournalEntry?> GetEntryByDateAsync(DateOnly date)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMoods).ThenInclude(sm => sm.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.EntryDate == date);
    }

    /// <summary>
    /// Check if an entry exists for a specific date
    /// </summary>
    public async Task<bool> EntryExistsForDateAsync(DateOnly date, int? excludeId = null)
    {
        var query = _context.JournalEntries.Where(e => e.EntryDate == date);
        if (excludeId.HasValue)
        {
            query = query.Where(e => e.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    /// <summary>
    /// Create a new journal entry
    /// </summary>
    public async Task<JournalEntry> CreateEntryAsync(JournalEntry entry, List<int> secondaryMoodIds, List<int> tagIds)
    {
        // Check if entry already exists for this date
        if (await EntryExistsForDateAsync(entry.EntryDate))
        {
            throw new InvalidOperationException($"An entry already exists for {entry.EntryDate}");
        }

        entry.CreatedAt = DateTime.Now;
        entry.UpdatedAt = DateTime.Now;
        entry.WordCount = CountWords(entry.Content);

        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync();

        // Add secondary moods (max 2)
        foreach (var moodId in secondaryMoodIds.Take(2))
        {
            _context.JournalEntrySecondaryMoods.Add(new JournalEntrySecondaryMood
            {
                JournalEntryId = entry.Id,
                MoodId = moodId
            });
        }

        // Add tags
        foreach (var tagId in tagIds)
        {
            _context.JournalEntryTags.Add(new JournalEntryTag
            {
                JournalEntryId = entry.Id,
                TagId = tagId
            });
        }

        await _context.SaveChangesAsync();

        return await GetEntryByIdAsync(entry.Id) ?? entry;
    }

    /// <summary>
    /// Update an existing journal entry
    /// </summary>
    public async Task<JournalEntry?> UpdateEntryAsync(int id, JournalEntry updatedEntry, List<int> secondaryMoodIds, List<int> tagIds)
    {
        var entry = await _context.JournalEntries
            .Include(e => e.SecondaryMoods)
            .Include(e => e.Tags)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (entry == null) return null;

        // Check if new date conflicts with another entry
        if (entry.EntryDate != updatedEntry.EntryDate && 
            await EntryExistsForDateAsync(updatedEntry.EntryDate, id))
        {
            throw new InvalidOperationException($"An entry already exists for {updatedEntry.EntryDate}");
        }

        entry.EntryDate = updatedEntry.EntryDate;
        entry.Title = updatedEntry.Title;
        entry.Content = updatedEntry.Content;
        entry.PrimaryMoodId = updatedEntry.PrimaryMoodId;
        entry.CategoryId = updatedEntry.CategoryId;
        entry.UpdatedAt = DateTime.Now;
        entry.WordCount = CountWords(updatedEntry.Content);

        // Update secondary moods
        _context.JournalEntrySecondaryMoods.RemoveRange(entry.SecondaryMoods);
        foreach (var moodId in secondaryMoodIds.Take(2))
        {
            _context.JournalEntrySecondaryMoods.Add(new JournalEntrySecondaryMood
            {
                JournalEntryId = entry.Id,
                MoodId = moodId
            });
        }

        // Update tags
        _context.JournalEntryTags.RemoveRange(entry.Tags);
        foreach (var tagId in tagIds)
        {
            _context.JournalEntryTags.Add(new JournalEntryTag
            {
                JournalEntryId = entry.Id,
                TagId = tagId
            });
        }

        await _context.SaveChangesAsync();

        return await GetEntryByIdAsync(id);
    }

    /// <summary>
    /// Delete a journal entry
    /// </summary>
    public async Task<bool> DeleteEntryAsync(int id)
    {
        var entry = await _context.JournalEntries.FindAsync(id);
        if (entry == null) return false;

        _context.JournalEntries.Remove(entry);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Get all dates that have entries (for calendar view)
    /// </summary>
    public async Task<List<DateOnly>> GetEntryDatesAsync()
    {
        return await _context.JournalEntries
            .Select(e => e.EntryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get entries within a date range (for export)
    /// </summary>
    public async Task<List<JournalEntry>> GetEntriesByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        return await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .Include(e => e.SecondaryMoods).ThenInclude(sm => sm.Mood)
            .Include(e => e.Tags).ThenInclude(t => t.Tag)
            .Include(e => e.Category)
            .Where(e => e.EntryDate >= startDate && e.EntryDate <= endDate)
            .OrderBy(e => e.EntryDate)
            .ToListAsync();
    }

    private int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
