using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;

namespace MyJournal.Services;

/// <summary>
/// Service for managing categories
/// </summary>
public class CategoryService
{
    private readonly JournalDbContext _context;

    public CategoryService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all categories
    /// </summary>
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    /// <summary>
    /// Get a category by ID
    /// </summary>
    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }
}
