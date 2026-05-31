using System.ComponentModel.DataAnnotations;

namespace UniManage.Models;

public class CourseMaterial
{
    [Key]
    public int MaterialId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required]
    public string LecturerId { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(500)]
    public string FilePathOrUrl { get; set; } = string.Empty;

    [Required]
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Course? Course { get; set; }
    public ApplicationUser? Lecturer { get; set; }
}
