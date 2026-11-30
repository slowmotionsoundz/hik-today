using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HIKToday.Web.Models;

/// <summary>
/// Tracks a parent or player attendance response for a scheduled event.
/// </summary>
public class Attendance
{
    public int Id { get; set; }

    public int ClubEventId { get; set; }
    public ClubEvent? ClubEvent { get; set; }

    [StringLength(120)]
    public string? UserId { get; set; }
    public IdentityUser? User { get; set; }

    [StringLength(120)]
    public string? VisitorId { get; set; }

    [Required]
    [StringLength(80)]
    public string PlayerName { get; set; } = "Parent RSVP";

    [Required]
    [StringLength(20)]
    public string Response { get; set; } = "Going";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
