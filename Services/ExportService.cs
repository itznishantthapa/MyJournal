using Markdig;
using MyJournal.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QColors = QuestPDF.Helpers.Colors;

namespace MyJournal.Services;

/// <summary>
/// Service for exporting journal entries to PDF
/// </summary>
public class ExportService
{
    private readonly JournalService _journalService;

    public ExportService(JournalService journalService)
    {
        _journalService = journalService;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <summary>
    /// Export journal entries to PDF
    /// </summary>
    public async Task<byte[]> ExportToPdfAsync(DateOnly startDate, DateOnly endDate)
    {
        var entries = await _journalService.GetEntriesByDateRangeAsync(startDate, endDate);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(QuestPDF.Helpers.PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text(text =>
                    {
                        text.Span("My Journal").Bold().FontSize(24);
                        text.EmptyLine();
                        text.Span($"Export: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}").FontSize(12).FontColor(QColors.Grey.Medium);
                    });

                page.Content()
                    .PaddingVertical(10)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        if (entries.Count == 0)
                        {
                            column.Item().Text("No entries found for the selected date range.")
                                .FontColor(QColors.Grey.Medium);
                        }
                        else
                        {
                            foreach (var entry in entries)
                            {
                                column.Item().Element(c => ComposeEntry(c, entry));
                            }
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeEntry(QuestPDF.Infrastructure.IContainer container, JournalEntry entry)
    {
        container.Border(1).BorderColor(QColors.Grey.Lighten2).Padding(10).Column(column =>
        {
            column.Spacing(5);

            // Date and Title
            column.Item().Row(row =>
            {
                row.RelativeItem().Text(entry.EntryDate.ToString("dddd, MMMM d, yyyy"))
                    .Bold().FontSize(14);
            });

            column.Item().Text(entry.Title).Bold().FontSize(12);

            // Mood
            column.Item().Row(row =>
            {
                row.ConstantItem(50).Text("Mood:").SemiBold();
                row.RelativeItem().Text($"{entry.PrimaryMood?.Emoji} {entry.PrimaryMood?.Name}");
            });

            // Secondary Moods
            if (entry.SecondaryMoods?.Any() == true)
            {
                var secondaryMoods = string.Join(", ", 
                    entry.SecondaryMoods.Select(sm => $"{sm.Mood?.Emoji} {sm.Mood?.Name}"));
                column.Item().Row(row =>
                {
                    row.ConstantItem(100).Text("Also feeling:").SemiBold();
                    row.RelativeItem().Text(secondaryMoods);
                });
            }

            // Tags
            if (entry.Tags?.Any() == true)
            {
                var tags = string.Join(", ", entry.Tags.Select(t => $"#{t.Tag?.Name}"));
                column.Item().Row(row =>
                {
                    row.ConstantItem(50).Text("Tags:").SemiBold();
                    row.RelativeItem().Text(tags);
                });
            }

            // Category
            if (entry.Category != null)
            {
                column.Item().Row(row =>
                {
                    row.ConstantItem(70).Text("Category:").SemiBold();
                    row.RelativeItem().Text(entry.Category.Name);
                });
            }

            column.Item().PaddingTop(5).LineHorizontal(1).LineColor(QColors.Grey.Lighten3);

            // Content (convert Markdown to plain text for PDF)
            var plainContent = StripMarkdown(entry.Content);
            column.Item().PaddingTop(5).Text(plainContent);

            // Metadata
            column.Item().PaddingTop(5).Text(text =>
            {
                text.Span($"Created: {entry.CreatedAt:g}").FontSize(9).FontColor(QColors.Grey.Medium);
                if (entry.UpdatedAt != entry.CreatedAt)
                {
                    text.Span($" | Updated: {entry.UpdatedAt:g}").FontSize(9).FontColor(QColors.Grey.Medium);
                }
                text.Span($" | {entry.WordCount} words").FontSize(9).FontColor(QColors.Grey.Medium);
            });
        });
    }

    /// <summary>
    /// Strip Markdown formatting for plain text output
    /// </summary>
    private string StripMarkdown(string markdown)
    {
        if (string.IsNullOrEmpty(markdown)) return string.Empty;

        // Simple markdown stripping
        var text = markdown;
        
        // Remove headers
        text = System.Text.RegularExpressions.Regex.Replace(text, @"^#+\s*", "", System.Text.RegularExpressions.RegexOptions.Multiline);
        
        // Remove bold/italic
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\*\*(.+?)\*\*", "$1");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\*(.+?)\*", "$1");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"__(.+?)__", "$1");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"_(.+?)_", "$1");
        
        // Remove links
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\[(.+?)\]\(.+?\)", "$1");
        
        // Remove bullet points
        text = System.Text.RegularExpressions.Regex.Replace(text, @"^\s*[-*+]\s+", "• ", System.Text.RegularExpressions.RegexOptions.Multiline);
        
        return text.Trim();
    }

    /// <summary>
    /// Convert Markdown to HTML for preview
    /// </summary>
    public string ConvertMarkdownToHtml(string markdown)
    {
        if (string.IsNullOrEmpty(markdown)) return string.Empty;
        
        var pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();

        return Markdown.ToHtml(markdown, pipeline);
    }
}
