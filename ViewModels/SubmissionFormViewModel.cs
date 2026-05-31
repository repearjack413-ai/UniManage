using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class SubmissionFormViewModel
{
    public int? SubmissionId { get; set; }

    [Required]
    public int AssignmentId { get; set; }

    [Required]
    [StringLength(4000)]
    [Display(Name = "Submission text")]
    public string SubmissionText { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "File path or URL")]
    public string? FilePath { get; set; }

    public IEnumerable<SelectListItem> Assignments { get; set; } = Array.Empty<SelectListItem>();
}
