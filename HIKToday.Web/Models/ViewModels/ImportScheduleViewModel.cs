using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// ViewModel for importing and syncing XPS schedules via .ics upload or pasted text.
/// </summary>
public class ImportScheduleViewModel
{
    [Required]
    [Display(Name = "Team")]
    public int TeamId { get; set; }

    public string InputMode { get; set; } = "ics";

    [Display(Name = "Calendar file (.ics)")]
    public IFormFile? IcsFile { get; set; }

    [Display(Name = "Paste XPS schedule")]
    public string? PastedText { get; set; }

    public string? UploadedIcsContent { get; set; }
    public string? UploadedFileName { get; set; }
    public string? ParseMessage { get; set; }
    public bool HasPreview { get; set; }

    public List<SelectListItem> Teams { get; set; } = [];
    public List<ImportPreviewRow> PreviewRows { get; set; } = [];
}

/// <summary>
/// Single preview row shown before syncing XPS sessions.
/// </summary>
public class ImportPreviewRow
{
    public string BadgeText { get; set; } = string.Empty;
    public string ActionType { get; set; } = "New";
    public string SummaryLine { get; set; } = string.Empty;
    public string DetailLine { get; set; } = string.Empty;
}
