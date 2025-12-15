using MoodSangalo.Data.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPdfContainer = QuestPDF.Infrastructure.IContainer;

namespace MoodSangalo.Services
{
    public class ExportService : IExportService
    {
        private readonly IJournalService _journalService;
        public ExportService(IJournalService journalService)
        {
            _journalService = journalService;
            QuestPDF.Settings.License = LicenseType.Community;
        }
        public async Task<byte[]> ExportDailyAsync(DateOnly date)
        {
            var entry = await _journalService.GetEntryByDateAsync(date);
            var entries = entry != null ? new List<JournalEntry> { entry } : new List<JournalEntry>();
            return await ExportToPdfAsync(date, date, $"Daily Journal - {date:MMM dd, yyyy}");
        }
        public async Task<byte[]> ExportWeeklyAsync(DateOnly weekStartDate)
        {
            // Get start of week (Sunday)
            var dayOfWeek = (int)weekStartDate.DayOfWeek;
            var startDate = weekStartDate.AddDays(-dayOfWeek);
            var endDate = startDate.AddDays(6);
            return await ExportToPdfAsync(startDate, endDate, $"Weekly Journal - {startDate:MMM dd} to {endDate:MMM dd, yyyy}");
        }
        public async Task<byte[]> ExportMonthlyAsync(int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            return await ExportToPdfAsync(startDate, endDate, $"Monthly Journal - {startDate:MMMM yyyy}");
        }
        public async Task<byte[]> ExportToPdfAsync(DateOnly startDate, DateOnly endDate, string title)
        {
            // Get all entries in date range
            var allEntries = await _journalService.GetEntriesAsync(1, 1000);
            var entries = allEntries
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .OrderBy(e => e.Date)
                .ToList();
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));
                    // Header
                    page.Header().Element(ComposeHeader);
                    // Content
                    page.Content().Element(c => ComposeContent(c, entries, title));
                    // Footer
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });
            return document.GeneratePdf();
        }
        private void ComposeHeader(QuestPdfContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("MoodSangalo Journal")
                        .FontSize(24)
                        .SemiBold()
                        .FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                    column.Item().Text($"Generated: {DateTime.Now:MMM dd, yyyy}")
                        .FontSize(10)
                        .FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                });
            });
        }
        private void ComposeContent(QuestPdfContainer container, List<JournalEntry> entries, string title)
        {
            container.PaddingVertical(20).Column(column =>
            {
                column.Spacing(15);
                // Title
                column.Item().Text(title)
                    .FontSize(20)
                    .SemiBold();
                // Summary
                column.Item().Text($"Total Entries: {entries.Count}")
                    .FontSize(12)
                    .FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);
                if (!entries.Any())
                {
                    column.Item().PaddingTop(30).Text("No entries found for this period.")
                        .FontSize(14)
                        .Italic()
                        .FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                    return;
                }
                // Entries
                foreach (var entry in entries)
                {
                    column.Item().Element(c => ComposeEntry(c, entry));
                }
            });
        }
        private void ComposeEntry(QuestPdfContainer container, JournalEntry entry)
        {
            container.Border(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                .Padding(15).Column(column =>
                {
                    column.Spacing(8);
                    // Date and Title
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text(entry.Date.ToString("dddd, MMMM dd, yyyy"))
                            .FontSize(14)
                            .SemiBold()
                            .FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                        if (!string.IsNullOrWhiteSpace(entry.Title))
                        {
                            row.AutoItem().Text(entry.Title)
                                .FontSize(14)
                                .SemiBold();
                        }
                    });
                    // Category
                    if (entry.Category != null)
                    {
                        column.Item().Text($"Category: {entry.Category.Name}")
                            .FontSize(10)
                            .FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                    }
                    // Moods
                    if (entry.EntryMoods.Any())
                    {
                        var moodNames = entry.EntryMoods
                            .Select(em => $"{em.Mood.Emoji} {em.Mood.Name}" + (em.IsPrimary ? " (Primary)" : ""))
                            .ToList();
                        column.Item().Text($"Moods: {string.Join(", ", moodNames)}")
                            .FontSize(10)
                            .FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                    }
                    // Tags
                    if (entry.Tags.Any())
                    {
                        column.Item().Text($"Tags: {string.Join(", ", entry.Tags.Select(t => t.Name))}")
                            .FontSize(10)
                            .FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                    }
                    // Content
                    column.Item().BorderTop(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten3)
                        .PaddingTop(8)
                        .Text(CleanMarkdown(entry.Content))
                        .FontSize(11)
                        .LineHeight(1.6f);
                    // Footer
                    column.Item().AlignRight().Text($"{entry.WordCount} words")
                        .FontSize(9)
                        .Italic()
                        .FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                });
        }
        private string CleanMarkdown(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return "";
            // Remove markdown syntax for PDF
            // Use @ prefix for verbatim strings or escape backslashes properly

            // Bold **text**
            content = System.Text.RegularExpressions.Regex.Replace(content, @"\*\*(.+?)\*\*", "$1");

            // Italic _text_
            content = System.Text.RegularExpressions.Regex.Replace(content, @"_(.+?)_", "$1");

            // Headers # 
            content = System.Text.RegularExpressions.Regex.Replace(content, @"^#+\s+", "", System.Text.RegularExpressions.RegexOptions.Multiline);

            // Lists - 
            content = System.Text.RegularExpressions.Regex.Replace(content, @"^-\s+", "• ", System.Text.RegularExpressions.RegexOptions.Multiline);

            // Links [text](url)
            content = System.Text.RegularExpressions.Regex.Replace(content, @"\[(.+?)\]\(.+?\)", "$1");
            return content;
        }
    }
}