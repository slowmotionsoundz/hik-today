using HIKToday.Web.Controllers;
using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Tests;

public class XpsImportTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly XpsScheduleSyncService _service;

    public XpsImportTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        var team = new Team { Name = "HIK U12 Boys", AgeGroup = "U12", XpsSourceName = "HIK U12 Drenge" };
        var kunst1 = new Pitch { Name = "Maglegårdsvej Kunst 1", Address = "Maglegårdsvej 12", IsOutdoor = true };
        var kunst2 = new Pitch { Name = "Maglegårdsvej Kunst 2", Address = "Maglegårdsvej 12", IsOutdoor = true };
        _context.Teams.Add(team);
        _context.Pitches.AddRange(kunst1, kunst2);
        _context.SaveChanges();

        _context.Events.Add(new ClubEvent
        {
            TeamId = team.Id,
            PitchId = kunst2.Id,
            Title = "Training",
            EventType = "Training",
            StartTime = DateTime.Today.AddHours(17),
            EndTime = DateTime.Today.AddHours(18).AddMinutes(30),
            Status = "Changed",
            XpsOriginalNote = "was Kunst 1",
            CoachNote = "Kunst 1 is frozen today."
        });
        _context.SaveChanges();

        _service = new XpsScheduleSyncService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public void ParseIcs_ExtractsEventsAndInfersMatchType()
    {
        var ics = """
        BEGIN:VCALENDAR
        BEGIN:VEVENT
        SUMMARY:U12 Training
          Session
        LOCATION:Maglegårdsvej Kunst 1
        DTSTART:20261201T170000
        DTEND:20261201T183000
        END:VEVENT
        BEGIN:VEVENT
        SUMMARY:Match vs. Lyngby
        LOCATION:Gentofte Sportspark
        DTSTART:20261205T100000
        END:VEVENT
        END:VCALENDAR
        """;

        var parsed = _service.ParseIcs(ics);

        Assert.Equal(2, parsed.Count);
        Assert.Equal("U12 Training Session", parsed[0].Title);
        Assert.Equal("Training", parsed[0].EventType);
        Assert.Equal("Maglegårdsvej Kunst 1", parsed[0].PitchName);
        Assert.Equal(new DateTime(2026, 12, 1, 17, 0, 0), parsed[0].StartTime);
        Assert.Equal(new DateTime(2026, 12, 1, 18, 30, 0), parsed[0].EndTime);

        Assert.Equal("Match vs. Lyngby", parsed[1].Title);
        Assert.Equal("Match", parsed[1].EventType);
        Assert.Equal(new DateTime(2026, 12, 5, 11, 30, 0), parsed[1].EndTime);
    }

    [Fact]
    public void ParsePlainText_ParsesIsoDateAndWeekdayLines()
    {
        var referenceDate = new DateTime(2026, 11, 27); // Friday
        var text = """
        2026-12-02 17:00-18:30 | Training | Maglegårdsvej Kunst 1
        Mon 17:30-19:00 | Match vs. B.93 | Gentofte Sportspark
        """;

        var parsed = _service.ParsePlainText(text, referenceDate);

        Assert.Equal(2, parsed.Count);
        Assert.Equal(new DateTime(2026, 12, 2, 17, 0, 0), parsed[0].StartTime);
        Assert.Equal("Training", parsed[0].EventType);
        Assert.Equal(new DateTime(2026, 11, 30, 17, 30, 0), parsed[1].StartTime);
        Assert.Equal("Match", parsed[1].EventType);
        Assert.Equal("Gentofte Sportspark", parsed[1].PitchName);
    }

    [Fact]
    public async Task ApplySyncAsync_AddsNewSessionsCreatesMissingPitchAndKeepsCoachChanges()
    {
        var team = await _context.Teams.FirstAsync();
        var today = DateTime.Today;
        var parsed = new List<ParsedXpsEvent>
        {
            // Matches today's Changed training session -> must NOT overwrite!
            new("Training", "Training", today.AddHours(17), today.AddHours(18).AddMinutes(30), "Maglegårdsvej Kunst 1"),
            // Brand new session on a new pitch
            new("Match vs. KB", "Match", today.AddDays(4).AddHours(10), today.AddDays(4).AddHours(11).AddMinutes(30), "KB Bane 3")
        };

        var preview = await _service.BuildPreviewAsync(team.Id, parsed);
        Assert.Equal(2, preview.Count);
        Assert.Equal("KeepChange", preview[0].ActionType);
        Assert.Equal("New", preview[1].ActionType);

        var result = await _service.ApplySyncAsync(team.Id, parsed);
        Assert.Equal(1, result.AddedCount);
        Assert.Equal(1, result.KeptChangesCount);
        Assert.Equal(0, result.SkippedDuplicatesCount);

        var todayEvent = await _context.Events.Include(e => e.Pitch).FirstAsync(e => e.StartTime.Date == today);
        Assert.Equal("Changed", todayEvent.Status);
        Assert.Equal("Maglegårdsvej Kunst 2", todayEvent.Pitch?.Name);

        var addedEvent = await _context.Events.Include(e => e.Pitch).FirstAsync(e => e.Title == "Match vs. KB");
        Assert.Equal("Confirmed", addedEvent.Status);
        Assert.Equal("KB Bane 3", addedEvent.Pitch?.Name);
    }

    [Fact]
    public async Task EventsController_Import_PreviewAndSyncWorkEndToEnd()
    {
        var team = await _context.Teams.FirstAsync();
        var controller = new EventsController(_context, _service)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new StubTempDataProvider())
        };

        var model = new ImportScheduleViewModel
        {
            TeamId = team.Id,
            InputMode = "text",
            PastedText = $"{DateTime.Today.AddDays(3):yyyy-MM-dd} 17:00-18:30 | Training | Kunst 1"
        };

        var previewResult = await controller.Import(model, "preview", CancellationToken.None);
        var viewResult = Assert.IsType<ViewResult>(previewResult);
        var previewVm = Assert.IsType<ImportScheduleViewModel>(viewResult.Model);
        Assert.True(previewVm.HasPreview);
        Assert.Single(previewVm.PreviewRows);
        Assert.Equal("New", previewVm.PreviewRows[0].ActionType);

        var syncResult = await controller.Import(model, "sync", CancellationToken.None);
        var redirect = Assert.IsType<RedirectToActionResult>(syncResult);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Equal(2, await _context.Events.CountAsync());
    }

    private sealed class StubTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
