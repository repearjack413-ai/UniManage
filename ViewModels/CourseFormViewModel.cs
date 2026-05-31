using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class CourseFormViewModel
{
    public int? CourseId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Course code")]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [Display(Name = "Course title")]
    public string CourseTitle { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Credits { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    [Required]
    [StringLength(20)]
    public string Semester { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Academic year")]
    public string AcademicYear { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Lecturer")]
    public string LecturerId { get; set; } = string.Empty;

    [Display(Name = "Prerequisite course")]
    public int? PrerequisiteCourseId { get; set; }

    public IEnumerable<SelectListItem> Lecturers { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Prerequisites { get; set; } = Array.Empty<SelectListItem>();
}
