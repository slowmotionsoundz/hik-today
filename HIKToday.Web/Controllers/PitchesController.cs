using HIKToday.Web.Data;
using HIKToday.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

/// <summary>
/// Manages HIK soccer pitches and venues.
/// </summary>
[Authorize(Roles = "Coach,Admin")]
public class PitchesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PitchesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var pitches = await _context.Pitches
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(pitches);
    }

    public IActionResult Create()
    {
        return View(new Pitch());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pitch pitch)
    {
        if (!ModelState.IsValid)
        {
            return View(pitch);
        }

        _context.Pitches.Add(pitch);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Added pitch {pitch.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pitch = await _context.Pitches.FindAsync(id);
        if (pitch is null)
        {
            return NotFound();
        }

        return View(pitch);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pitch model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var pitch = await _context.Pitches.FindAsync(id);
        if (pitch is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        pitch.Name = model.Name.Trim();
        pitch.Address = (model.Address ?? string.Empty).Trim();
        pitch.SurfaceType = (model.SurfaceType ?? string.Empty).Trim();
        pitch.IsOutdoor = model.IsOutdoor;

        await _context.SaveChangesAsync();
        TempData["Message"] = $"Updated pitch {pitch.Name}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var pitch = await _context.Pitches
            .Include(p => p.Events)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pitch is null)
        {
            return NotFound();
        }

        if (pitch.Events.Count > 0)
        {
            TempData["Message"] = $"Cannot remove {pitch.Name} while events still use it.";
            return RedirectToAction(nameof(Index));
        }

        _context.Pitches.Remove(pitch);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Removed pitch {pitch.Name}.";
        return RedirectToAction(nameof(Index));
    }
}
