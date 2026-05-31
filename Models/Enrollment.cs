using System.ComponentModel.DataAnnotations;

using UniManage.Models.Enums;

namespace UniManage.Models;

public class Enrollment
{
    [Key]
    public int EnrollmentId { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    public int CourseId { get; set; }

    [Required]
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    [Required]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public decimal? FinalGrade { get; set; }

    public ApplicationUser? Student { get; set; }
    public Course? Course { get; set; }
}
