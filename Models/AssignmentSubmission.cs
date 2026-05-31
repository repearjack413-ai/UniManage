using System.ComponentModel.DataAnnotations;

using UniManage.Models.Enums;

namespace UniManage.Models;

public class AssignmentSubmission
{
    [Key]
    public int SubmissionId { get; set; }

    [Required]
    public int AssignmentId { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string SubmissionText { get; set; } = string.Empty;

    [StringLength(500)]
    public string? FilePath { get; set; }

    [Required]
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsLate { get; set; }

    public decimal? MarksAwarded { get; set; }

    [StringLength(2000)]
    public string? Feedback { get; set; }

    public DateTime? GradedAt { get; set; }

    [Required]
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;

    public Assignment? Assignment { get; set; }
    public ApplicationUser? Student { get; set; }
}
