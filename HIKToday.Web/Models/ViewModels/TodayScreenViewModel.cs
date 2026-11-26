namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// ViewModel for the parent-facing Today screen.
/// </summary>
public class TodayScreenViewModel
{
    public string TeamName { get; set; } = "HIK U12 Boys";
    public List<EventCardViewModel> Events { get; set; } = [];
    public bool WeatherAvailable { get; set; }
}

/// <summary>
/// Presentation data for a single event card on the Today screen.
/// </summary>
public class EventCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string PitchName { get; set; } = string.Empty;
    public string DayLabel { get; set; } = string.Empty;
    public string TimeRangeLabel { get; set; } = string.Empty;
    public string Status { get; set; } = "Confirmed";
    public string StatusBadgeText { get; set; } = "Confirmed";
    public string? CoachNote { get; set; }
    public WeatherPillViewModel? Weather { get; set; }
    public int GoingCount { get; set; }
    public string? CurrentUserResponse { get; set; }
}
