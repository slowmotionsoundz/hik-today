using HIKToday.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Services;

/// <summary>
/// Wakes up once a day in the background to check the XPS schedule and add upcoming sessions
/// without overwriting any time changes, cancellations, or events posted from WhatsApp.
/// </summary>
public class XpsDailyAutoSyncHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<XpsDailyAutoSyncHostedService> _logger;

    public XpsDailyAutoSyncHostedService(
        IServiceScopeFactory scopeFactory,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<XpsDailyAutoSyncHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalHours = _configuration.GetValue("XpsAutoSync:IntervalHours", 24);
        if (intervalHours <= 0)
        {
            intervalHours = 24;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunDailySyncOnceAsync(DateTime.Today, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Daily XPS background sync encountered an error and will retry next cycle.");
            }

            await Task.Delay(TimeSpan.FromHours(intervalHours), stoppingToken);
        }
    }

    public async Task<XpsSyncResult?> RunDailySyncOnceAsync(
        DateTime referenceDate,
        CancellationToken cancellationToken = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var syncService = scope.ServiceProvider.GetRequiredService<IXpsScheduleSyncService>();

        var teamName = _configuration.GetValue<string>("XpsAutoSync:DefaultTeamName") ?? "HIK U14 T1";
        var team = await context.Teams
            .FirstOrDefaultAsync(t => t.Name == teamName, cancellationToken)
            ?? await context.Teams.FirstOrDefaultAsync(cancellationToken);

        if (team is null)
        {
            return null;
        }

        IReadOnlyList<ParsedXpsEvent> parsedEvents;
        var calendarUrl = _configuration.GetValue<string>("XpsAutoSync:CalendarIcsUrl");

        if (!string.IsNullOrWhiteSpace(calendarUrl))
        {
            var client = _httpClientFactory.CreateClient();
            var icsContent = await client.GetStringAsync(calendarUrl, cancellationToken);
            parsedEvents = syncService.ParseIcs(icsContent);
        }
        else
        {
            parsedEvents = BuildBaselineWeeklyXpsEvents(referenceDate);
        }

        if (parsedEvents.Count == 0)
        {
            return new XpsSyncResult(0, 0, 0);
        }

        var result = await syncService.ApplySyncAsync(team.Id, parsedEvents, cancellationToken);
        _logger.LogInformation(
            "Daily XPS check completed for {TeamName}: {Added} added, {Kept} kept with local changes, {Skipped} already up to date.",
            team.Name,
            result.AddedCount,
            result.KeptChangesCount,
            result.SkippedDuplicatesCount);

        return result;
    }

    /// <summary>
    /// Generates the baseline HIK U14 weekly XPS timetable (Mon/Tue 17:30-18:45, Thu/Fri 16:10-17:25)
    /// used when no external .ics URL is configured.
    /// </summary>
    public static List<ParsedXpsEvent> BuildBaselineWeeklyXpsEvents(DateTime referenceDate)
    {
        var today = referenceDate.Date;
        return
        [
            CreateSlot(today, DayOfWeek.Monday, 17, 30, 18, 45, "Training", "Training", "Maglegårdsvej Kunst 1"),
            CreateSlot(today, DayOfWeek.Tuesday, 17, 30, 18, 45, "Training", "Training", "Maglegårdsvej Kunst 1"),
            CreateSlot(today, DayOfWeek.Thursday, 16, 10, 17, 25, "Training", "Training", "Maglegårdsvej Kunst 1"),
            CreateSlot(today, DayOfWeek.Friday, 16, 10, 17, 25, "Training", "Training", "Maglegårdsvej Kunst 1")
        ];
    }

    private static ParsedXpsEvent CreateSlot(
        DateTime today,
        DayOfWeek dayOfWeek,
        int startHour,
        int startMinute,
        int endHour,
        int endMinute,
        string title,
        string eventType,
        string pitchName)
    {
        var delta = ((int)dayOfWeek - (int)today.DayOfWeek + 7) % 7;
        var date = today.AddDays(delta);
        var start = date.AddHours(startHour).AddMinutes(startMinute);
        var end = date.AddHours(endHour).AddMinutes(endMinute);
        return new ParsedXpsEvent(title, eventType, start, end, pitchName);
    }
}
