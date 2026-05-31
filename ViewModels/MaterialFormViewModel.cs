using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class MaterialFormViewModel
{
    public int? MaterialId { get; set; }

    [Required]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(500)]
    [Display(Name = "File path or URL")]
    public string FilePathOrUrl { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> Courses { get; set; } = Array.Empty<SelectListItem>();
}
