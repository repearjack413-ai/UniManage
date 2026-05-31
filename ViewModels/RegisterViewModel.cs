using System.ComponentModel.DataAnnotations;

namespace UniManage.ViewModels;

public class RegisterViewModel
{
    [Required]
    [Display(Name = "Full name")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Role")]
    public string SelectedRole { get; set; } = string.Empty;

    [Display(Name = "Student number")]
    public string? StudentNumber { get; set; }

    [Display(Name = "Lecturer number")]
    public string? LecturerNumber { get; set; }

    public string? Department { get; set; }
}
