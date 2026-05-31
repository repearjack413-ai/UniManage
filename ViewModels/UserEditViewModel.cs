using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class UserEditViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Full name")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Student number")]
    public string? StudentNumber { get; set; }

    [StringLength(30)]
    [Display(Name = "Lecturer number")]
    public string? LecturerNumber { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    public IEnumerable<SelectListItem> Roles { get; set; } = Array.Empty<SelectListItem>();
}
