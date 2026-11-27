using HIKToday.Web.Models.ViewModels;

namespace HIKToday.Web.Services;

public sealed record ParsedXpsEvent(
    string Title,
    string EventType,
    DateTime StartTime,
    DateTime EndTime,
    string PitchName);

public sealed record XpsSyncResult(
    int AddedCount,
    int KeptChangesCount,
    int SkippedDuplicatesCount);

/// <summary>
/// Parses .ics calendar exports or pasted XPS text and safely syncs baseline sessions.
/// </summary>
public interface IXpsScheduleSyncService
{
    List<ParsedXpsEvent> ParseIcs(string icsContent);
    List<ParsedXpsEvent> ParsePlainText(string textContent, DateTime referenceDate);
    Task<List<ImportPreviewRow>> BuildPreviewAsync(int teamId, IReadOnlyList<ParsedXpsEvent> parsedEvents, CancellationToken cancellationToken = default);
    Task<XpsSyncResult> ApplySyncAsync(int teamId, IReadOnlyList<ParsedXpsEvent> parsedEvents, CancellationToken cancellationToken = default);
}
