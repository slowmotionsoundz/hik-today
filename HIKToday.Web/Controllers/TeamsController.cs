using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

/// <summary>
/// Manages HIK squads (T1, T2) and lets parents highlight their child's team.
/// </summary>
public class TeamsController : Controller
{
    public const string MyTeamCookieName = "hik_my_team_id";
    private readonly ApplicationDbContext _context;

    public TeamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        int? myTeamId = null;
        if (Request?.Cookies.TryGetValue(MyTeamCookieName, out var rawId) == true &&
            int.TryParse(rawId, out var parsedId))
        {
            myTeamId = parsedId;
        }

        var teams = await _context.Teams
            .Include(t => t.Events)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        var vm = new TeamsIndexViewModel
        {
            MyTeamId = myTeamId,
            Teams = teams.Select(t => new TeamCardViewModel
            {
                Id = t.Id,
                Name = t.Name,
                AgeGroup = t.AgeGroup,
                XpsSourceName = t.XpsSourceName,
                UpcomingSessionCount = t.Events.Count(e => e.StartTime >= today),
                IsMyTeam = myTeamId == t.Id
            }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetMyTeam(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        Response?.Cookies.Append(MyTeamCookieName, team.Id.ToString(), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(180)
        });

        TempData["Message"] = $"{team.Name} is now set as your team.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Coach,Admin")]
    public IActionResult Create()
    {
        return View(new Team { AgeGroup = "U14" });
    }

    [HttpPost]
    [Authorize(Roles = "Coach,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Team team)
    {
        if (!ModelState.IsValid)
        {
            return View(team);
        }

        team.Name = team.Name.Trim();
        team.AgeGroup = team.AgeGroup.Trim();
        team.XpsSourceName = team.XpsSourceName.Trim();

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Added team {team.Name}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        return View(team);
    }

    [HttpPost]
    [Authorize(Roles = "Coach,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Team model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var team = await _context.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        team.Name = model.Name.Trim();
        team.AgeGroup = model.AgeGroup.Trim();
        team.XpsSourceName = model.XpsSourceName.Trim();

        await _context.SaveChangesAsync();
        TempData["Message"] = $"Updated team {team.Name}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Coach,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var team = await _context.Teams
            .Include(t => t.Events)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (team is null)
        {
            return NotFound();
        }

        if (team.Events.Count > 0)
        {
            TempData["Message"] = $"Cannot remove {team.Name} while events still use it.";
            return RedirectToAction(nameof(Index));
        }

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Removed team {team.Name}.";
        return RedirectToAction(nameof(Index));
    }
}
