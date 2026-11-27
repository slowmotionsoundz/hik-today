namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// ViewModel for the Session Details and Attendance Roster page.
/// </summary>
public class EventDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string PitchName { get; set; } = string.Empty;
    public string PitchSurface { get; set; } = string.Empty;
    public string DayLabel { get; set; } = string.Empty;
    public string TimeRangeLabel { get; set; } = string.Empty;
    public string Status { get; set; } = "Confirmed";
    public string StatusBadgeText { get; set; } = "Confirmed";
    public string? CoachNote { get; set; }
    public WeatherPillViewModel? Weather { get; set; }
    public int GoingCount { get; set; }
    public int NotGoingCount { get; set; }
    public List<RosterRowViewModel> Roster { get; set; } = [];
}

/// <summary>
/// Single player attendance entry on the Session Details roster.
/// </summary>
public class RosterRowViewModel
{
    public int AttendanceId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string Response { get; set; } = "Going";
}
