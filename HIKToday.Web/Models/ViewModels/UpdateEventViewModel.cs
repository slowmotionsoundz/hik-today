using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// Form ViewModel for coaches creating or updating an event.
/// </summary>
public class UpdateEventViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Team")]
    public int TeamId { get; set; }

    [Required]
    [Display(Name = "Pitch or location")]
    public int PitchId { get; set; }

    [StringLength(160)]
    [Display(Name = "Location / address")]
    public string? CustomLocation { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Type")]
    public string EventType { get; set; } = "Training";

    [Required]
    [DataType(DataType.Date)]
    public DateTime EventDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Time)]
    public TimeSpan StartTime { get; set; } = new(17, 0, 0);

    [Required]
    [DataType(DataType.Time)]
    public TimeSpan EndTime { get; set; } = new(18, 30, 0);

    [Required]
    public string Status { get; set; } = "Confirmed";

    [StringLength(120)]
    [Display(Name = "Original XPS info (optional)")]
    public string? XpsOriginalNote { get; set; }

    [StringLength(300)]
    [Display(Name = "Note for parents (optional)")]
    public string? CoachNote { get; set; }

    public string HeaderLabel { get; set; } = string.Empty;
    public List<SelectListItem> Teams { get; set; } = [];
    public List<SelectListItem> Pitches { get; set; } = [];
}
