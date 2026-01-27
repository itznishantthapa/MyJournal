using Microsoft.EntityFrameworkCore;
using MyJournal.Data;
using MyJournal.Models;

namespace MyJournal.Services;

/// <summary>
/// Service for streak tracking and analytics
/// </summary>
public class AnalyticsService
{
    private readonly JournalDbContext _context;

    public AnalyticsService(JournalDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get streak information
    /// </summary>
    public async Task<StreakInfo> GetStreakInfoAsync()
    {
        var entryDates = await _context.JournalEntries
            .Select(e => e.EntryDate)
            .OrderByDescending(d => d)
            .ToListAsync();

        if (entryDates.Count == 0)
        {
            return new StreakInfo();
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentStreak = 0;
        var longestStreak = 0;
        var tempStreak = 1;

        // Calculate current streak (from today or yesterday)
        var lastEntryDate = entryDates.First();
        if (lastEntryDate == today || lastEntryDate == today.AddDays(-1))
        {
            currentStreak = 1;
            var checkDate = lastEntryDate.AddDays(-1);
            foreach (var date in entryDates.Skip(1))
            {
                if (date == checkDate)
                {
                    currentStreak++;
                    checkDate = checkDate.AddDays(-1);
                }
                else
                {
                    break;
                }
            }
        }

        // Calculate longest streak
        var sortedDates = entryDates.OrderBy(d => d).ToList();
        for (int i = 1; i < sortedDates.Count; i++)
        {
            if (sortedDates[i] == sortedDates[i - 1].AddDays(1))
            {
                tempStreak++;
            }
            else
            {
                longestStreak = Math.Max(longestStreak, tempStreak);
                tempStreak = 1;
            }
        }
        longestStreak = Math.Max(longestStreak, tempStreak);

        // Calculate missed days in last 30 days
        var thirtyDaysAgo = today.AddDays(-30);
        var datesInRange = entryDates.Where(d => d >= thirtyDaysAgo && d <= today).ToHashSet();
        var missedDays = 0;
        for (var date = thirtyDaysAgo; date <= today; date = date.AddDays(1))
        {
            if (!datesInRange.Contains(date))
            {
                missedDays++;
            }
        }

        return new StreakInfo
        {
            CurrentStreak = currentStreak,
            LongestStreak = longestStreak,
            MissedDaysLast30 = missedDays,
            TotalEntries = entryDates.Count,
            LastEntryDate = lastEntryDate
        };
    }

    /// <summary>
    /// Get mood distribution statistics
    /// </summary>
    public async Task<Dictionary<string, int>> GetMoodDistributionAsync(int? days = null)
    {
        var query = _context.JournalEntries.Include(e => e.PrimaryMood).AsQueryable();

        if (days.HasValue)
        {
            var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-days.Value));
            query = query.Where(e => e.EntryDate >= startDate);
        }

        var distribution = await query
            .GroupBy(e => e.PrimaryMood.Name)
            .Select(g => new { Mood = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Mood, x => x.Count);

        return distribution;
    }

    /// <summary>
    /// Get mood category distribution
    /// </summary>
    public async Task<Dictionary<MoodCategory, int>> GetMoodCategoryDistributionAsync(int? days = null)
    {
        var query = _context.JournalEntries.Include(e => e.PrimaryMood).AsQueryable();

        if (days.HasValue)
        {
            var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-days.Value));
            query = query.Where(e => e.EntryDate >= startDate);
        }

        var distribution = await query
            .GroupBy(e => e.PrimaryMood.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Category, x => x.Count);

        return distribution;
    }

    /// <summary>
    /// Get tag usage statistics
    /// </summary>
    public async Task<Dictionary<string, int>> GetTagUsageAsync(int? days = null)
    {
        var query = _context.JournalEntryTags.Include(jt => jt.Tag).Include(jt => jt.JournalEntry).AsQueryable();

        if (days.HasValue)
        {
            var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-days.Value));
            query = query.Where(jt => jt.JournalEntry.EntryDate >= startDate);
        }

        var usage = await query
            .GroupBy(jt => jt.Tag.Name)
            .Select(g => new { Tag = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Tag, x => x.Count);

        return usage;
    }

    /// <summary>
    /// Get word count trends (average words per entry over time)
    /// </summary>
    public async Task<List<WordCountTrend>> GetWordCountTrendsAsync(int days = 30)
    {
        var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-days));

        var entries = await _context.JournalEntries
            .Where(e => e.EntryDate >= startDate)
            .OrderBy(e => e.EntryDate)
            .Select(e => new { e.EntryDate, e.WordCount })
            .ToListAsync();

        return entries.Select(e => new WordCountTrend
        {
            Date = e.EntryDate,
            WordCount = e.WordCount
        }).ToList();
    }

    /// <summary>
    /// Get most frequent moods
    /// </summary>
    public async Task<List<(Mood Mood, int Count)>> GetMostFrequentMoodsAsync(int top = 5)
    {
        var moods = await _context.JournalEntries
            .Include(e => e.PrimaryMood)
            .GroupBy(e => e.PrimaryMood)
            .Select(g => new { Mood = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        return moods.Select(x => (x.Mood, x.Count)).ToList();
    }

    /// <summary>
    /// Get total word count
    /// </summary>
    public async Task<int> GetTotalWordCountAsync()
    {
        return await _context.JournalEntries.SumAsync(e => e.WordCount);
    }

    /// <summary>
    /// Get average word count per entry
    /// </summary>
    public async Task<double> GetAverageWordCountAsync()
    {
        var count = await _context.JournalEntries.CountAsync();
        if (count == 0) return 0;

        var total = await _context.JournalEntries.SumAsync(e => e.WordCount);
        return (double)total / count;
    }
}

/// <summary>
/// Streak information model
/// </summary>
public class StreakInfo
{
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int MissedDaysLast30 { get; set; }
    public int TotalEntries { get; set; }
    public DateOnly? LastEntryDate { get; set; }
}

/// <summary>
/// Word count trend model
/// </summary>
public class WordCountTrend
{
    public DateOnly Date { get; set; }
    public int WordCount { get; set; }
}
