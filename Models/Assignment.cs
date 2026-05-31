using System.ComponentModel.DataAnnotations;

namespace UniManage.Models;

public class Assignment
{
    [Key]
    public int AssignmentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required]
    public string LecturerId { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime Deadline { get; set; }

    [Range(1, int.MaxValue)]
    public int TotalMarks { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Course? Course { get; set; }
    public ApplicationUser? Lecturer { get; set; }
    public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
}
