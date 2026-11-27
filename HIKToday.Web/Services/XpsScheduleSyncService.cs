using System.Globalization;
using System.Text.RegularExpressions;
using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Services;

/// <summary>
/// Parses .ics calendars or pasted XPS lines and syncs new sessions without overwriting coach changes.
/// </summary>
public partial class XpsScheduleSyncService : IXpsScheduleSyncService
{
    private readonly ApplicationDbContext _context;

    public XpsScheduleSyncService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<ParsedXpsEvent> ParseIcs(string icsContent)
    {
        if (string.IsNullOrWhiteSpace(icsContent))
        {
            return [];
        }

        // Unfold RFC 5545 folded lines before splitting.
        var unfolded = icsContent.Replace("\r\n ", "").Replace("\n ", "").Replace("\r\n\t", "").Replace("\n\t", "");
        var lines = unfolded.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        var results = new List<ParsedXpsEvent>();
        var inEvent = false;
        string? summary = null;
        string? location = null;
        DateTime? dtStart = null;
        DateTime? dtEnd = null;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (line.Equals("BEGIN:VEVENT", StringComparison.OrdinalIgnoreCase))
            {
                inEvent = true;
                summary = null;
                location = null;
                dtStart = null;
                dtEnd = null;
                continue;
            }

            if (line.Equals("END:VEVENT", StringComparison.OrdinalIgnoreCase))
            {
                if (inEvent && dtStart.HasValue && !string.IsNullOrWhiteSpace(summary))
                {
                    var end = dtEnd ?? dtStart.Value.AddMinutes(90);
                    if (end <= dtStart.Value)
                    {
                        end = dtStart.Value.AddMinutes(90);
                    }

                    var title = summary.Trim();
                    results.Add(new ParsedXpsEvent(
                        title,
                        InferEventType(title),
                        dtStart.Value,
                        end,
                        string.IsNullOrWhiteSpace(location) ? "Maglegårdsvej Kunst 1" : location.Trim()));
                }

                inEvent = false;
                continue;
            }

            if (!inEvent)
            {
                continue;
            }

            var colonIndex = line.IndexOf(':');
            if (colonIndex <= 0)
            {
                continue;
            }

            var keyPart = line[..colonIndex];
            var keyName = keyPart.Split(';')[0].ToUpperInvariant();
            var value = UnescapeIcsText(line[(colonIndex + 1)..].Trim());

            switch (keyName)
            {
                case "SUMMARY":
                    summary = value;
                    break;
                case "LOCATION":
                    location = value;
                    break;
                case "DTSTART":
                    dtStart = ParseIcsDateTime(value);
                    break;
                case "DTEND":
                    dtEnd = ParseIcsDateTime(value);
                    break;
            }
        }

        return results;
    }

    public List<ParsedXpsEvent> ParsePlainText(string textContent, DateTime referenceDate)
    {
        if (string.IsNullOrWhiteSpace(textContent))
        {
            return [];
        }

        var results = new List<ParsedXpsEvent>();
        var lines = textContent.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(['|', '·', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                continue;
            }

            if (!TryParseDateAndTimeRange(parts[0], referenceDate.Date, out var startTime, out var endTime))
            {
                continue;
            }

            var title = parts[1].Trim();
            var pitch = parts.Length >= 3 ? parts[2].Trim() : "Maglegårdsvej Kunst 1";

            results.Add(new ParsedXpsEvent(
                title,
                InferEventType(title),
                startTime,
                endTime,
                pitch));
        }

        return results;
    }

    public async Task<List<ImportPreviewRow>> BuildPreviewAsync(
        int teamId,
        IReadOnlyList<ParsedXpsEvent> parsedEvents,
        CancellationToken cancellationToken = default)
    {
        var existingEvents = await _context.Events
            .Include(e => e.Pitch)
            .Where(e => e.TeamId == teamId)
            .ToListAsync(cancellationToken);

        var rows = new List<ImportPreviewRow>(parsedEvents.Count);
        foreach (var parsed in parsedEvents)
        {
            var match = FindMatchingEvent(existingEvents, parsed);
            if (match is null)
            {
                rows.Add(new ImportPreviewRow
                {
                    BadgeText = "New",
                    ActionType = "New",
                    SummaryLine = $"{FormatDay(parsed.StartTime)} {parsed.StartTime:HH:mm} - {parsed.EndTime:HH:mm} · {parsed.Title}",
                    DetailLine = parsed.PitchName
                });
                continue;
            }

            var hasCoachEdit = match.Status is "Changed" or "Cancelled" || !string.IsNullOrWhiteSpace(match.CoachNote);
            if (hasCoachEdit)
            {
                rows.Add(new ImportPreviewRow
                {
                    BadgeText = "Keep change",
                    ActionType = "KeepChange",
                    SummaryLine = $"{FormatDay(match.StartTime)} {match.StartTime:HH:mm} · {match.Title}",
                    DetailLine = $"Coach edit kept: {match.Status} ({match.Pitch?.Name ?? parsed.PitchName})"
                });
            }
            else
            {
                rows.Add(new ImportPreviewRow
                {
                    BadgeText = "Already added",
                    ActionType = "AlreadySynced",
                    SummaryLine = $"{FormatDay(match.StartTime)} {match.StartTime:HH:mm} - {match.EndTime:HH:mm} · {match.Title}",
                    DetailLine = match.Pitch?.Name ?? parsed.PitchName
                });
            }
        }

        return rows;
    }

    public async Task<XpsSyncResult> ApplySyncAsync(
        int teamId,
        IReadOnlyList<ParsedXpsEvent> parsedEvents,
        CancellationToken cancellationToken = default)
    {
        var existingEvents = await _context.Events
            .Where(e => e.TeamId == teamId)
            .ToListAsync(cancellationToken);

        var pitches = await _context.Pitches.ToListAsync(cancellationToken);

        var added = 0;
        var keptChanges = 0;
        var duplicates = 0;

        foreach (var parsed in parsedEvents)
        {
            var match = FindMatchingEvent(existingEvents, parsed);
            if (match is not null)
            {
                var hasCoachEdit = match.Status is "Changed" or "Cancelled" || !string.IsNullOrWhiteSpace(match.CoachNote);
                if (hasCoachEdit)
                {
                    keptChanges++;
                }
                else
                {
                    duplicates++;
                }
                continue;
            }

            var pitch = ResolveOrCreatePitch(pitches, parsed.PitchName);
            if (pitch.Id == 0)
            {
                await _context.SaveChangesAsync(cancellationToken);
            }

            var newEvent = new ClubEvent
            {
                TeamId = teamId,
                PitchId = pitch.Id,
                Title = parsed.Title,
                EventType = parsed.EventType,
                StartTime = parsed.StartTime,
                EndTime = parsed.EndTime,
                Status = "Confirmed"
            };

            _context.Events.Add(newEvent);
            existingEvents.Add(newEvent);
            added++;
        }

        if (added > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        return new XpsSyncResult(added, keptChanges, duplicates);
    }

    private Pitch ResolveOrCreatePitch(List<Pitch> pitches, string pitchName)
    {
        var normalized = pitchName.Trim();
        var exact = pitches.FirstOrDefault(p => p.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
        {
            return exact;
        }

        var partial = pitches.FirstOrDefault(p =>
            p.Name.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains(p.Name, StringComparison.OrdinalIgnoreCase));
        if (partial is not null)
        {
            return partial;
        }

        var created = new Pitch
        {
            Name = normalized,
            Address = "Hellerup",
            SurfaceType = "Artificial turf",
            IsOutdoor = true
        };
        _context.Pitches.Add(created);
        pitches.Add(created);
        return created;
    }

    private static ClubEvent? FindMatchingEvent(List<ClubEvent> existingEvents, ParsedXpsEvent parsed)
    {
        return existingEvents.FirstOrDefault(e =>
            e.StartTime.Date == parsed.StartTime.Date &&
            (
                (e.StartTime.Hour == parsed.StartTime.Hour && e.StartTime.Minute == parsed.StartTime.Minute) ||
                e.Title.Equals(parsed.Title, StringComparison.OrdinalIgnoreCase)
            ));
    }

    private static string InferEventType(string title)
    {
        var lower = title.ToLowerInvariant();
        return lower.Contains("match") || lower.Contains("vs") || lower.Contains("kamp")
            ? "Match"
            : "Training";
    }

    private static DateTime? ParseIcsDateTime(string value)
    {
        if (value.EndsWith('Z') &&
            DateTime.TryParseExact(value, "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var utc))
        {
            return utc.ToLocalTime();
        }

        if (DateTime.TryParseExact(value, "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            return local;
        }

        if (DateTime.TryParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateOnly))
        {
            return dateOnly.AddHours(17);
        }

        return null;
    }

    private static bool TryParseDateAndTimeRange(string token, DateTime referenceDate, out DateTime startTime, out DateTime endTime)
    {
        startTime = default;
        endTime = default;

        var match = PlainScheduleLineRegex().Match(token.Trim());
        if (!match.Success)
        {
            return false;
        }

        var datePart = match.Groups["date"].Value.Trim();
        DateTime targetDate;
        if (DateTime.TryParseExact(datePart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            targetDate = parsedDate.Date;
        }
        else if (TryResolveDayName(datePart, referenceDate, out var resolvedDate))
        {
            targetDate = resolvedDate;
        }
        else
        {
            return false;
        }

        if (!TimeSpan.TryParseExact(match.Groups["start"].Value, @"h\:mm", CultureInfo.InvariantCulture, out var startSpan) &&
            !TimeSpan.TryParseExact(match.Groups["start"].Value, @"hh\:mm", CultureInfo.InvariantCulture, out startSpan))
        {
            return false;
        }

        startTime = targetDate + startSpan;

        if (match.Groups["end"].Success &&
            (TimeSpan.TryParseExact(match.Groups["end"].Value, @"h\:mm", CultureInfo.InvariantCulture, out var endSpan) ||
             TimeSpan.TryParseExact(match.Groups["end"].Value, @"hh\:mm", CultureInfo.InvariantCulture, out endSpan)) &&
            endSpan > startSpan)
        {
            endTime = targetDate + endSpan;
        }
        else
        {
            endTime = startTime.AddMinutes(90);
        }

        return true;
    }

    private static bool TryResolveDayName(string token, DateTime referenceDate, out DateTime resolved)
    {
        resolved = referenceDate;
        if (token.Equals("Today", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (token.Equals("Tomorrow", StringComparison.OrdinalIgnoreCase))
        {
            resolved = referenceDate.AddDays(1);
            return true;
        }

        DayOfWeek? targetDay = token.ToLowerInvariant() switch
        {
            "mon" or "monday" => DayOfWeek.Monday,
            "tue" or "tuesday" => DayOfWeek.Tuesday,
            "wed" or "wednesday" => DayOfWeek.Wednesday,
            "thu" or "thursday" => DayOfWeek.Thursday,
            "fri" or "friday" => DayOfWeek.Friday,
            "sat" or "saturday" => DayOfWeek.Saturday,
            "sun" or "sunday" => DayOfWeek.Sunday,
            _ => null
        };

        if (!targetDay.HasValue)
        {
            return false;
        }

        var delta = ((int)targetDay.Value - (int)referenceDate.DayOfWeek + 7) % 7;
        resolved = referenceDate.AddDays(delta);
        return true;
    }

    private static string UnescapeIcsText(string value) =>
        value.Replace("\\n", " ").Replace("\\,", ",").Replace("\\;", ";");

    private static string FormatDay(DateTime dateTime) =>
        dateTime.Date == DateTime.Today ? "Today" : dateTime.ToString("ddd d MMM");

    [GeneratedRegex(@"^(?<date>(?:\d{4}-\d{2}-\d{2}|[A-Za-z]+))\s+(?<start>\d{1,2}:\d{2})(?:\s*-\s*(?<end>\d{1,2}:\d{2}))?$", RegexOptions.Compiled)]
    private static partial Regex PlainScheduleLineRegex();
}
