namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// ViewModel for the Teams directory showing HIK U14 squads and the active My Team highlight.
/// </summary>
public class TeamsIndexViewModel
{
    public int? MyTeamId { get; set; }
    public List<TeamCardViewModel> Teams { get; set; } = [];
}

/// <summary>
/// Presentation data for a single team card.
/// </summary>
public class TeamCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AgeGroup { get; set; } = string.Empty;
    public string XpsSourceName { get; set; } = string.Empty;
    public int UpcomingSessionCount { get; set; }
    public bool IsMyTeam { get; set; }
}
