using HIKToday.Web.Data;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

/// <summary>
/// Read-only JSON API exposing HIK today schedule events and live Hellerup weather.
/// </summary>
[ApiController]
[Route("api/schedule")]
public class ScheduleApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWeatherService _weatherService;

    public ScheduleApiController(ApplicationDbContext context, IWeatherService weatherService)
    {
        _context = context;
        _weatherService = weatherService;
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetToday(CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var events = await _context.Events
            .Include(e => e.Team)
            .Include(e => e.Pitch)
            .Include(e => e.Attendances)
            .Where(e => e.StartTime >= today)
            .OrderBy(e => e.StartTime)
            .ToListAsync(cancellationToken);

        var items = new List<object>(events.Count);
        foreach (var ev in events)
        {
            var weather = ev.Pitch is { IsOutdoor: true }
                ? await _weatherService.GetHellerupForecastAsync(ev.StartTime, cancellationToken)
                : null;

            items.Add(new
            {
                id = ev.Id,
                title = ev.Title,
                eventType = ev.EventType,
                team = ev.Team?.Name ?? "HIK",
                pitch = ev.Pitch?.Name ?? "TBD",
                startTime = ev.StartTime,
                endTime = ev.EndTime,
                status = ev.Status,
                xpsOriginalNote = ev.XpsOriginalNote,
                coachNote = ev.CoachNote,
                goingCount = ev.Attendances.Count(a => a.Response == "Going"),
                weather = weather is null
                    ? null
                    : new
                    {
                        summary = weather.Summary,
                        temperatureC = weather.TemperatureC,
                        windLabel = weather.WindLabel,
                        rainLabel = weather.RainLabel
                    }
            });
        }

        return Ok(items);
    }
}
