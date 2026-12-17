using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

/// <summary>
/// Coach and Admin CRUD endpoints for creating, updating, and removing schedule events.
/// </summary>
[Authorize(Roles = "Coach,Admin")]
public class EventsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IXpsScheduleSyncService _syncService;
    private readonly IWeatherService _weatherService;

    public EventsController(
        ApplicationDbContext context,
        IXpsScheduleSyncService? syncService = null,
        IWeatherService? weatherService = null)
    {
        _context = context;
        _syncService = syncService ?? new XpsScheduleSyncService(context);
        _weatherService = weatherService!;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var ev = await _context.Events
            .Include(e => e.Team)
            .Include(e => e.Pitch)
            .Include(e => e.Attendances)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (ev is null)
        {
            return NotFound();
        }

        WeatherPillViewModel? weather = null;
        if (ev.Pitch is { IsOutdoor: true } && _weatherService is not null)
        {
            weather = await _weatherService.GetHellerupForecastAsync(ev.StartTime, cancellationToken);
        }

        var today = DateTime.Today;
        var dayLabel = ScheduleDateFormatter.FormatDayLabel(ev.StartTime, today);

        var statusBadgeText = ev.Status == "Changed"
            ? (string.IsNullOrWhiteSpace(ev.XpsOriginalNote) ? "Changed from XPS" : $"Changed from XPS ({ev.XpsOriginalNote.Trim()})")
            : ev.Status;

        var roster = ev.Attendances
            .OrderByDescending(a => a.Response == "Going")
            .ThenBy(a => a.PlayerName)
            .Select(a => new RosterRowViewModel
            {
                AttendanceId = a.Id,
                PlayerName = a.PlayerName,
                Response = a.Response
            })
            .ToList();

        var vm = new EventDetailsViewModel
        {
            Id = ev.Id,
            Title = ev.Title,
            EventType = ev.EventType,
            TeamName = ev.Team?.Name ?? "HIK U14",
            PitchName = !string.IsNullOrWhiteSpace(ev.CustomLocation) ? ev.CustomLocation : (ev.Pitch?.Name ?? "Pitch TBD"),
            PitchSurface = ev.Pitch?.SurfaceType ?? "Artificial turf",
            DayLabel = dayLabel,
            TimeRangeLabel = $"{ev.StartTime:HH:mm} - {ev.EndTime:HH:mm}",
            Status = ev.Status,
            StatusBadgeText = statusBadgeText,
            CoachNote = ev.CoachNote,
            Weather = weather,
            GoingCount = roster.Count(r => r.Response == "Going"),
            NotGoingCount = roster.Count(r => r.Response == "NotGoing"),
            Roster = roster
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAttendance(int id, int eventId)
    {
        var row = await _context.Attendances.FirstOrDefaultAsync(a => a.Id == id && a.ClubEventId == eventId);
        if (row is null)
        {
            return NotFound();
        }

        _context.Attendances.Remove(row);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Removed {row.PlayerName} from roster.";
        return RedirectToAction(nameof(Details), new { id = eventId });
    }

    public async Task<IActionResult> Create()
    {
        var vm = new UpdateEventViewModel
        {
            EventDate = DateTime.Today,
            StartTime = new TimeSpan(17, 0, 0),
            EndTime = new TimeSpan(18, 30, 0),
            Status = "Confirmed",
            HeaderLabel = "New Event"
        };

        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UpdateEventViewModel model)
    {
        if (model.EndTime <= model.StartTime)
        {
            ModelState.AddModelError(nameof(model.EndTime), "End time must be after start time.");
        }

        if (!ModelState.IsValid)
        {
            model.HeaderLabel = "New Event";
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        var ev = new ClubEvent
        {
            TeamId = model.TeamId,
            PitchId = model.PitchId,
            CustomLocation = string.IsNullOrWhiteSpace(model.CustomLocation) ? null : model.CustomLocation.Trim(),
            Title = model.Title.Trim(),
            EventType = model.EventType,
            StartTime = model.EventDate.Date + model.StartTime,
            EndTime = model.EventDate.Date + model.EndTime,
            Status = model.Status,
            XpsOriginalNote = string.IsNullOrWhiteSpace(model.XpsOriginalNote) ? null : model.XpsOriginalNote.Trim(),
            CoachNote = string.IsNullOrWhiteSpace(model.CoachNote) ? null : model.CoachNote.Trim()
        };

        _context.Events.Add(ev);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Added {ev.Title} to the schedule.";
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ev = await _context.Events
            .Include(e => e.Team)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (ev is null)
        {
            return NotFound();
        }

        var vm = new UpdateEventViewModel
        {
            Id = ev.Id,
            TeamId = ev.TeamId,
            PitchId = ev.PitchId,
            CustomLocation = ev.CustomLocation,
            Title = ev.Title,
            EventType = ev.EventType,
            EventDate = ev.StartTime.Date,
            StartTime = ev.StartTime.TimeOfDay,
            EndTime = ev.EndTime.TimeOfDay,
            Status = ev.Status,
            XpsOriginalNote = ev.XpsOriginalNote,
            CoachNote = ev.CoachNote,
            HeaderLabel = BuildHeaderLabel(ev)
        };

        await PopulateDropdownsAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateEventViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var ev = await _context.Events
            .Include(e => e.Team)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (ev is null)
        {
            return NotFound();
        }

        if (model.EndTime <= model.StartTime)
        {
            ModelState.AddModelError(nameof(model.EndTime), "End time must be after start time.");
        }

        if (!ModelState.IsValid)
        {
            model.HeaderLabel = BuildHeaderLabel(ev);
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        ev.TeamId = model.TeamId;
        ev.PitchId = model.PitchId;
        ev.CustomLocation = string.IsNullOrWhiteSpace(model.CustomLocation) ? null : model.CustomLocation.Trim();
        ev.Title = model.Title.Trim();
        ev.EventType = model.EventType;
        ev.StartTime = model.EventDate.Date + model.StartTime;
        ev.EndTime = model.EventDate.Date + model.EndTime;
        ev.Status = model.Status;
        ev.XpsOriginalNote = string.IsNullOrWhiteSpace(model.XpsOriginalNote) ? null : model.XpsOriginalNote.Trim();
        ev.CoachNote = string.IsNullOrWhiteSpace(model.CoachNote) ? null : model.CoachNote.Trim();

        await _context.SaveChangesAsync();
        TempData["Message"] = $"Saved update for {ev.Title}.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev is null)
        {
            return NotFound();
        }

        _context.Events.Remove(ev);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Removed {ev.Title}.";
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Import()
    {
        var vm = new ImportScheduleViewModel
        {
            InputMode = "ics",
            Teams = await GetTeamSelectListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(ImportScheduleViewModel model, string? submitAction, CancellationToken cancellationToken)
    {
        model.Teams = await GetTeamSelectListAsync();

        var parsedEvents = new List<ParsedXpsEvent>();
        if (model.InputMode == "text")
        {
            parsedEvents = _syncService.ParsePlainText(model.PastedText ?? string.Empty, DateTime.Today);
        }
        else
        {
            var icsContent = model.UploadedIcsContent;
            if (model.IcsFile is { Length: > 0 })
            {
                using var reader = new StreamReader(model.IcsFile.OpenReadStream());
                icsContent = await reader.ReadToEndAsync(cancellationToken);
                model.UploadedIcsContent = icsContent;
                model.UploadedFileName = model.IcsFile.FileName;
            }

            if (!string.IsNullOrWhiteSpace(icsContent))
            {
                parsedEvents = _syncService.ParseIcs(icsContent);
            }
        }

        if (parsedEvents.Count == 0)
        {
            model.ParseMessage = model.InputMode == "text"
                ? "Could not find any sessions. Try a line like: Mon 17:00-18:30 | Training | Maglegårdsvej Kunst 1"
                : "Choose a valid .ics calendar file or switch to Paste XPS text.";
            return View(model);
        }

        if (string.Equals(submitAction, "preview", StringComparison.OrdinalIgnoreCase))
        {
            model.PreviewRows = await _syncService.BuildPreviewAsync(model.TeamId, parsedEvents, cancellationToken);
            model.HasPreview = true;
            return View(model);
        }

        var result = await _syncService.ApplySyncAsync(model.TeamId, parsedEvents, cancellationToken);
        TempData["Message"] = result.KeptChangesCount > 0
            ? $"Synced {result.AddedCount} new {(result.AddedCount == 1 ? "session" : "sessions")} from XPS (kept {result.KeptChangesCount} coach {(result.KeptChangesCount == 1 ? "change" : "changes")})."
            : $"Synced {result.AddedCount} new {(result.AddedCount == 1 ? "session" : "sessions")} from XPS.";

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoadDemoWeek(int? teamId, CancellationToken cancellationToken)
    {
        var team = teamId.HasValue
            ? await _context.Teams.FirstOrDefaultAsync(t => t.Id == teamId.Value, cancellationToken)
            : await _context.Teams.FirstOrDefaultAsync(t => t.Name.Contains("T1"), cancellationToken)
              ?? await _context.Teams.FirstOrDefaultAsync(cancellationToken);

        if (team is null)
        {
            TempData["Message"] = "No teams found to load demo sessions for.";
            return RedirectToAction("Index", "Home");
        }

        var demoEvents = XpsDailyAutoSyncHostedService.BuildBaselineWeeklyXpsEvents(DateTime.Today);
        var result = await _syncService.ApplySyncAsync(team.Id, demoEvents, cancellationToken);

        TempData["Message"] = result.AddedCount > 0
            ? $"Loaded {result.AddedCount} demo {(result.AddedCount == 1 ? "session" : "sessions")} from the HIK U14 XPS weekly schedule."
            : "Demo week sessions are already loaded.";

        return RedirectToAction("Index", "Home");
    }

    private Task<List<SelectListItem>> GetTeamSelectListAsync() =>
        _context.Teams
            .OrderBy(t => t.Name)
            .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
            .ToListAsync();

    private async Task PopulateDropdownsAsync(UpdateEventViewModel vm)
    {
        vm.Teams = await _context.Teams
            .OrderBy(t => t.Name)
            .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
            .ToListAsync();

        vm.Pitches = await _context.Pitches
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem(p.Name, p.Id.ToString()))
            .ToListAsync();
    }

    private static string BuildHeaderLabel(ClubEvent ev)
    {
        var dayPart = ev.StartTime.Date == DateTime.Today
            ? "Today"
            : ev.StartTime.ToString("ddd d MMM");
        var ageGroup = ev.Team?.AgeGroup;
        var prefix = string.IsNullOrWhiteSpace(ageGroup) ? ev.Title : $"{ageGroup} {ev.Title}";
        return $"{prefix} · {dayPart} {ev.StartTime:HH:mm}";
    }
}
