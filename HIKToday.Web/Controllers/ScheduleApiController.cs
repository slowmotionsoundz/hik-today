using HIKToday.Web.Data;
using HIKToday.Web.Models.Dtos;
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
    public async Task<ActionResult<List<ScheduleEventDto>>> GetToday(CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var events = await _context.Events
            .Include(e => e.Team)
            .Include(e => e.Pitch)
            .Include(e => e.Attendances)
            .Where(e => e.StartTime >= today)
            .OrderBy(e => e.StartTime)
            .ToListAsync(cancellationToken);

        var items = new List<ScheduleEventDto>(events.Count);
        foreach (var ev in events)
        {
            var weather = ev.Pitch is { IsOutdoor: true }
                ? await _weatherService.GetHellerupForecastAsync(ev.StartTime, cancellationToken)
                : null;

            items.Add(new ScheduleEventDto
            {
                Id = ev.Id,
                Title = ev.Title,
                EventType = ev.EventType,
                Team = ev.Team?.Name ?? "HIK",
                Pitch = !string.IsNullOrWhiteSpace(ev.CustomLocation) ? ev.CustomLocation : (ev.Pitch?.Name ?? "TBD"),
                StartTime = ev.StartTime,
                EndTime = ev.EndTime,
                Status = ev.Status,
                XpsOriginalNote = ev.XpsOriginalNote,
                CoachNote = ev.CoachNote,
                GoingCount = ev.Attendances.Count(a => a.Response == "Going"),
                Weather = weather is null
                    ? null
                    : new WeatherSummaryDto
                    {
                        Summary = weather.Summary,
                        TemperatureC = weather.TemperatureC,
                        WindLabel = weather.WindLabel,
                        RainLabel = weather.RainLabel
                    }
            });
        }

        return Ok(items);
    }
}
