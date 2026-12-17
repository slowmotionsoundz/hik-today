using Microsoft.AspNetCore.Mvc.Rendering;

namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// ViewModel for the parent-facing Today screen with search and filter state.
/// </summary>
public class TodayScreenViewModel
{
    public string TeamName { get; set; } = "HIK U12 Boys";
    public List<EventCardViewModel> Events { get; set; } = [];
    public bool WeatherAvailable { get; set; }

    public string? SearchQuery { get; set; }
    public string SelectedStatus { get; set; } = "All";
    public int? SelectedTeamId { get; set; }
    public int UpcomingCount { get; set; }
    public int ChangedCount { get; set; }
    public List<SelectListItem> Teams { get; set; } = [];
    public NextUpViewModel? NextUp { get; set; }

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(SearchQuery) ||
        SelectedStatus != "All" ||
        SelectedTeamId.HasValue;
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

/// <summary>
/// Summary of the next upcoming session for the hero card.
/// </summary>
public class NextUpViewModel
{
    public int EventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string PitchName { get; set; } = string.Empty;
    public string CountdownLabel { get; set; } = string.Empty;
    public string TimeLabel { get; set; } = string.Empty;
    public string? WeatherSummary { get; set; }
    public int GoingCount { get; set; }
}
