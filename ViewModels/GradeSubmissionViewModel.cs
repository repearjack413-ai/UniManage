using System.ComponentModel.DataAnnotations;

namespace UniManage.ViewModels;

public class GradeSubmissionViewModel
{
    public int SubmissionId { get; set; }

    [Required]
    [Range(0, 1000)]
    public decimal MarksAwarded { get; set; }

    [StringLength(2000)]
    public string? Feedback { get; set; }
}
