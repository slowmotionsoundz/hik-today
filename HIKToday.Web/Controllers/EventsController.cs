using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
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

    public EventsController(ApplicationDbContext context)
    {
        _context = context;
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
