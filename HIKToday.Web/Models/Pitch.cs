using System.ComponentModel.DataAnnotations;

namespace HIKToday.Web.Models;

/// <summary>
/// Represents a soccer pitch or training venue used by HIK teams.
/// </summary>
public class Pitch
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    public string Address { get; set; } = string.Empty;

    [StringLength(40)]
    public string SurfaceType { get; set; } = "Artificial turf";

    public bool IsOutdoor { get; set; } = true;

    public List<ClubEvent> Events { get; set; } = [];
}
