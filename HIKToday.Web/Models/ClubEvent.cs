using System.ComponentModel.DataAnnotations;

namespace HIKToday.Web.Models;

/// <summary>
/// Represents a scheduled HIK training session or match with XPS change tracking.
/// </summary>
public class ClubEvent
{
    public int Id { get; set; }

    public int TeamId { get; set; }
    public Team? Team { get; set; }

    public int PitchId { get; set; }
    public Pitch? Pitch { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string EventType { get; set; } = "Training";

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Confirmed";

    [StringLength(120)]
    public string? XpsOriginalNote { get; set; }

    [StringLength(300)]
    public string? CoachNote { get; set; }

    [StringLength(160)]
    public string? CustomLocation { get; set; }

    public List<Attendance> Attendances { get; set; } = [];
}
