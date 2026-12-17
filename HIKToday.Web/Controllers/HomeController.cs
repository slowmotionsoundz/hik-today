using System.Diagnostics;
using System.Security.Claims;
using HIKToday.Web.Data;
using HIKToday.Web.Models;
using HIKToday.Web.Models.ViewModels;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

public class HomeController : Controller
{
    private const string VisitorCookieName = "hik_visitor_id";

    private readonly ApplicationDbContext _context;
    private readonly IWeatherService _weatherService;

    public HomeController(ApplicationDbContext context, IWeatherService weatherService)
    {
        _context = context;
        _weatherService = weatherService;
    }

    public async Task<IActionResult> Index(
        string? q,
        string? status,
        int? teamId,
        CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var (authUserId, visitorId) = GetCurrentResponder(createCookieIfMissing: false);
        var selectedStatus = NormalizeStatusFilter(status);

        if (!teamId.HasValue &&
            Request?.Query.ContainsKey("teamId") != true &&
            Request?.Cookies.TryGetValue(TeamsController.MyTeamCookieName, out var rawMyTeam) == true &&
            int.TryParse(rawMyTeam, out var myTeamId))
        {
            teamId = myTeamId;
        }

        var teams = await _context.Teams
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        var upcomingQuery = _context.Events
            .Include(e => e.Team)
            .Include(e => e.Pitch)
            .Include(e => e.Attendances)
            .Where(e => e.StartTime >= today);

        var teamScopedQuery = upcomingQuery;
        if (teamId.HasValue)
        {
            teamScopedQuery = teamScopedQuery.Where(e => e.TeamId == teamId.Value);
        }

        var upcomingCount = await teamScopedQuery.CountAsync(cancellationToken);
        var changedCount = await teamScopedQuery.CountAsync(e => e.Status == "Changed", cancellationToken);

        var filteredQuery = teamScopedQuery;

        if (selectedStatus != "All")
        {
            filteredQuery = filteredQuery.Where(e => e.Status == selectedStatus);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            filteredQuery = filteredQuery.Where(e =>
                e.Title.ToLower().Contains(term) ||
                (e.Pitch != null && e.Pitch.Name.ToLower().Contains(term)) ||
                (e.Team != null && e.Team.Name.ToLower().Contains(term)) ||
                (e.CoachNote != null && e.CoachNote.ToLower().Contains(term)) ||
                (e.XpsOriginalNote != null && e.XpsOriginalNote.ToLower().Contains(term)));
        }

        var events = await filteredQuery
            .OrderBy(e => e.StartTime)
            .ToListAsync(cancellationToken);

        var cards = new List<EventCardViewModel>(events.Count);
        var weatherAvailable = false;

        foreach (var ev in events)
        {
            WeatherPillViewModel? weather = null;
            if (ev.Pitch is { IsOutdoor: true })
            {
                weather = await _weatherService.GetHellerupForecastAsync(ev.StartTime, cancellationToken);
                if (weather is not null)
                {
                    weatherAvailable = true;
                }
            }

            var userRsvp = authUserId is not null
                ? ev.Attendances.FirstOrDefault(a => a.UserId == authUserId)?.Response
                : (visitorId is null
                    ? null
                    : ev.Attendances.FirstOrDefault(a => a.VisitorId == visitorId)?.Response);

            cards.Add(new EventCardViewModel
            {
                Id = ev.Id,
                Title = ev.Title,
                EventType = ev.EventType,
                TeamName = ev.Team?.Name ?? "HIK U12 Boys",
                PitchName = !string.IsNullOrWhiteSpace(ev.CustomLocation) ? ev.CustomLocation : (ev.Pitch?.Name ?? "Pitch TBD"),
                DayLabel = ScheduleDateFormatter.FormatDayLabel(ev.StartTime, today),
                TimeRangeLabel = $"{ev.StartTime:HH:mm} - {ev.EndTime:HH:mm}",
                Status = ev.Status,
                StatusBadgeText = FormatStatusBadge(ev.Status, ev.XpsOriginalNote),
                CoachNote = ev.CoachNote,
                Weather = weather,
                GoingCount = ev.Attendances.Count(a => a.Response == "Going"),
                CurrentUserResponse = userRsvp
            });
        }

        var teamItems = new List<SelectListItem>
        {
            new("All teams", "", teamId is null)
        };
        teamItems.AddRange(teams.Select(t => new SelectListItem(t.Name, t.Id.ToString(), teamId == t.Id)));

        var headerTeamName = teamId.HasValue
            ? teams.FirstOrDefault(t => t.Id == teamId.Value)?.Name ?? "HIK Youth"
            : (teams.Count == 1 ? teams[0].Name : "All HIK Teams");

        var nextEvent = events.FirstOrDefault(e => e.Status != "Cancelled");
        NextUpViewModel? nextUp = null;
        if (nextEvent is not null)
        {
            var nextCard = cards.First(c => c.Id == nextEvent.Id);
            nextUp = new NextUpViewModel
            {
                EventId = nextEvent.Id,
                Title = nextEvent.Title,
                TeamName = nextEvent.Team?.Name ?? headerTeamName,
                PitchName = !string.IsNullOrWhiteSpace(nextEvent.CustomLocation) ? nextEvent.CustomLocation : (nextEvent.Pitch?.Name ?? "Pitch TBD"),
                CountdownLabel = FormatCountdown(nextEvent.StartTime, DateTime.Now),
                TimeLabel = $"{nextEvent.StartTime:HH:mm}",
                WeatherSummary = nextCard.Weather?.Summary,
                GoingCount = nextCard.GoingCount
            };
        }

        var vm = new TodayScreenViewModel
        {
            TeamName = headerTeamName,
            Events = cards,
            WeatherAvailable = weatherAvailable,
            SearchQuery = q?.Trim(),
            SelectedStatus = selectedStatus,
            SelectedTeamId = teamId,
            UpcomingCount = upcomingCount,
            ChangedCount = changedCount,
            Teams = teamItems,
            NextUp = nextUp
        };

        return View(vm);
    }

    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var teams = await _context.Teams
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        int? myTeamId = null;
        if (Request?.Cookies.TryGetValue(TeamsController.MyTeamCookieName, out var rawMyTeam) == true &&
            int.TryParse(rawMyTeam, out var parsedId))
        {
            myTeamId = parsedId;
        }

        ViewBag.MyTeam = myTeamId.HasValue
            ? teams.FirstOrDefault(t => t.Id == myTeamId.Value)?.Name
            : null;

        var (authUserId, _) = GetCurrentResponder(createCookieIfMissing: false);
        if (authUserId is not null)
        {
            var claims = await _context.UserClaims
                .Where(c => c.UserId == authUserId &&
                    (c.ClaimType == PlayerProfileHelper.PlayerNameClaim || c.ClaimType == PlayerProfileHelper.JerseyNumberClaim))
                .ToListAsync(cancellationToken);
            ViewBag.PlayerName = claims.FirstOrDefault(c => c.ClaimType == PlayerProfileHelper.PlayerNameClaim)?.ClaimValue;
            ViewBag.JerseyNumber = claims.FirstOrDefault(c => c.ClaimType == PlayerProfileHelper.JerseyNumberClaim)?.ClaimValue;
        }

        return View(teams);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePlayerProfile(string? playerName, string? jerseyNumber, CancellationToken cancellationToken)
    {
        var (authUserId, _) = GetCurrentResponder(createCookieIfMissing: false);
        if (authUserId is null)
        {
            return Challenge();
        }

        var trimmedName = playerName?.Trim();
        var trimmedJersey = jerseyNumber?.Trim().TrimStart('#');

        var existingClaims = await _context.UserClaims
            .Where(c => c.UserId == authUserId &&
                (c.ClaimType == PlayerProfileHelper.PlayerNameClaim || c.ClaimType == PlayerProfileHelper.JerseyNumberClaim))
            .ToListAsync(cancellationToken);
        _context.UserClaims.RemoveRange(existingClaims);

        if (!string.IsNullOrWhiteSpace(trimmedName))
        {
            _context.UserClaims.Add(new Microsoft.AspNetCore.Identity.IdentityUserClaim<string>
            {
                UserId = authUserId,
                ClaimType = PlayerProfileHelper.PlayerNameClaim,
                ClaimValue = trimmedName.Length > 40 ? trimmedName[..40] : trimmedName
            });
        }
        if (!string.IsNullOrWhiteSpace(trimmedJersey))
        {
            _context.UserClaims.Add(new Microsoft.AspNetCore.Identity.IdentityUserClaim<string>
            {
                UserId = authUserId,
                ClaimType = PlayerProfileHelper.JerseyNumberClaim,
                ClaimValue = trimmedJersey.Length > 6 ? trimmedJersey[..6] : trimmedJersey
            });
        }

        var fallback = User.Identity?.Name ?? "Parent";
        var displayName = PlayerProfileHelper.FormatDisplayName(trimmedName, trimmedJersey, fallback);
        var userAttendances = await _context.Attendances
            .Where(a => a.UserId == authUserId)
            .ToListAsync(cancellationToken);
        foreach (var att in userAttendances)
        {
            att.PlayerName = displayName;
        }

        await _context.SaveChangesAsync(cancellationToken);
        TempData["Message"] = $"Saved player: {displayName}";
        return RedirectToAction(nameof(Me));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetLanguage(string culture, string? returnUrl)
    {
        var normalized = culture == "da" ? "da" : "en";
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(normalized)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Me));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rsvp(int eventId, string response, CancellationToken cancellationToken)
    {
        if (response != "Going" && response != "NotGoing")
        {
            return BadRequest();
        }

        var ev = await _context.Events.FindAsync([eventId], cancellationToken);
        if (ev is null)
        {
            return NotFound();
        }

        var (authUserId, visitorId) = GetCurrentResponder(createCookieIfMissing: true);
        var fallbackLabel = User.Identity?.IsAuthenticated == true
            ? (User.Identity.Name ?? "Parent")
            : "Parent";
        var playerLabel = fallbackLabel;

        if (authUserId is not null)
        {
            var claims = await _context.UserClaims
                .Where(c => c.UserId == authUserId &&
                    (c.ClaimType == PlayerProfileHelper.PlayerNameClaim || c.ClaimType == PlayerProfileHelper.JerseyNumberClaim))
                .ToListAsync(cancellationToken);
            var pName = claims.FirstOrDefault(c => c.ClaimType == PlayerProfileHelper.PlayerNameClaim)?.ClaimValue;
            var pJersey = claims.FirstOrDefault(c => c.ClaimType == PlayerProfileHelper.JerseyNumberClaim)?.ClaimValue;
            playerLabel = PlayerProfileHelper.FormatDisplayName(pName, pJersey, fallbackLabel);
        }

        var existing = authUserId is not null
            ? await _context.Attendances.FirstOrDefaultAsync(
                a => a.ClubEventId == eventId && a.UserId == authUserId, cancellationToken)
            : await _context.Attendances.FirstOrDefaultAsync(
                a => a.ClubEventId == eventId && a.VisitorId == visitorId, cancellationToken);

        if (existing is null)
        {
            _context.Attendances.Add(new Attendance
            {
                ClubEventId = eventId,
                UserId = authUserId,
                VisitorId = authUserId is null ? visitorId : null,
                PlayerName = playerLabel,
                Response = response,
                UpdatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.PlayerName = playerLabel;
            existing.Response = response;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        var message = response == "Going"
            ? $"Marked Going for {ev.Title}."
            : $"Marked Can't make it for {ev.Title}.";

        if (Request.Headers.XRequestedWith == "XMLHttpRequest" ||
            Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            var goingCount = await _context.Attendances.CountAsync(
                a => a.ClubEventId == eventId && a.Response == "Going",
                cancellationToken);
            return Json(new { eventId, response, goingCount, message });
        }

        TempData["Message"] = message;

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private (string? authUserId, string? visitorId) GetCurrentResponder(bool createCookieIfMissing)
    {
        var authId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(authId))
        {
            return (authId, null);
        }

        if (Request?.Cookies.TryGetValue(VisitorCookieName, out var cookieId) == true &&
            !string.IsNullOrWhiteSpace(cookieId))
        {
            return (null, cookieId);
        }

        if (!createCookieIfMissing || Response is null)
        {
            return (null, null);
        }

        var newId = $"guest-{Guid.NewGuid():N}";
        Response.Cookies.Append(VisitorCookieName, newId, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(90)
        });
        return (null, newId);
    }

    private static string NormalizeStatusFilter(string? status) => status switch
    {
        "Changed" => "Changed",
        "Confirmed" => "Confirmed",
        _ => "All"
    };

    private static string FormatStatusBadge(string status, string? xpsOriginalNote)
    {
        if (status == "Changed")
        {
            return string.IsNullOrWhiteSpace(xpsOriginalNote)
                ? "Changed from XPS"
                : $"Changed from XPS ({xpsOriginalNote.Trim()})";
        }

        return status;
    }

    private static string FormatCountdown(DateTime startTime, DateTime now)
    {
        var diff = startTime - now;
        if (diff.TotalMinutes <= 0)
        {
            return "Now";
        }
        if (diff.TotalMinutes < 60)
        {
            return $"in {Math.Max(1, (int)Math.Ceiling(diff.TotalMinutes))} min";
        }
        if (diff.TotalHours < 24)
        {
            var hours = (int)diff.TotalHours;
            var mins = diff.Minutes;
            return mins > 0 ? $"in {hours} h {mins} min" : $"in {hours} h";
        }

        var days = (int)Math.Ceiling((startTime.Date - now.Date).TotalDays);
        return days == 1 ? "Tomorrow" : $"in {days} days";
    }
}
