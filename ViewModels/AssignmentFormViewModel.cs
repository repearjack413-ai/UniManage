using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class AssignmentFormViewModel
{
    public int? AssignmentId { get; set; }

    [Required]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Deadline { get; set; }

    [Range(1, 1000)]
    [Display(Name = "Total marks")]
    public int TotalMarks { get; set; }

    public IEnumerable<SelectListItem> Courses { get; set; } = Array.Empty<SelectListItem>();
}
