namespace HIKToday.Web.Models.Dtos;

/// <summary>
/// JSON DTO representing a scheduled club event returned by the schedule API.
/// </summary>
public class ScheduleEventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public string Pitch { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? XpsOriginalNote { get; set; }
    public string? CoachNote { get; set; }
    public int GoingCount { get; set; }
    public WeatherSummaryDto? Weather { get; set; }
}

/// <summary>
/// JSON DTO representing the Hellerup weather summary for an outdoor event.
/// </summary>
public class WeatherSummaryDto
{
    public string Summary { get; set; } = string.Empty;
    public int TemperatureC { get; set; }
    public string WindLabel { get; set; } = string.Empty;
    public string RainLabel { get; set; } = string.Empty;
}
