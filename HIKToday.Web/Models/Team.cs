using System.ComponentModel.DataAnnotations;

namespace HIKToday.Web.Models;

/// <summary>
/// Represents a HIK youth soccer team tracked in the schedule.
/// </summary>
public class Team
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(30)]
    public string AgeGroup { get; set; } = string.Empty;

    [StringLength(80)]
    public string XpsSourceName { get; set; } = string.Empty;

    public List<ClubEvent> Events { get; set; } = [];
}
