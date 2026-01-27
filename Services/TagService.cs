using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;

namespace MyJournal.Services;

/// <summary>
/// Service for managing tags
/// </summary>
public class TagService
{
    private readonly JournalDbContext _context;

    public TagService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all tags
    /// </summary>
    public async Task<List<Tag>> GetAllTagsAsync()
    {
        return await _context.Tags.OrderBy(t => t.IsCustom).ThenBy(t => t.Name).ToListAsync();
    }

    /// <summary>
    /// Get pre-defined tags only
    /// </summary>
    public async Task<List<Tag>> GetPredefinedTagsAsync()
    {
        return await _context.Tags.Where(t => !t.IsCustom).OrderBy(t => t.Name).ToListAsync();
    }

    /// <summary>
    /// Get custom tags only
    /// </summary>
    public async Task<List<Tag>> GetCustomTagsAsync()
    {
        return await _context.Tags.Where(t => t.IsCustom).OrderBy(t => t.Name).ToListAsync();
    }

    /// <summary>
    /// Get a tag by ID
    /// </summary>
    public async Task<Tag?> GetTagByIdAsync(int id)
    {
        return await _context.Tags.FindAsync(id);
    }

    /// <summary>
    /// Create a custom tag
    /// </summary>
    public async Task<Tag> CreateTagAsync(string name)
    {
        // Check if tag already exists
        var existingTag = await _context.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
        if (existingTag != null)
        {
            return existingTag;
        }

        var tag = new Tag
        {
            Name = name,
            IsCustom = true
        };

        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();

        return tag;
    }

    /// <summary>
    /// Delete a custom tag
    /// </summary>
    public async Task<bool> DeleteTagAsync(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null || !tag.IsCustom) return false;

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
        return true;
    }
}
