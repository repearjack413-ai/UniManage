namespace UniManage.ViewModels;

public class AssignmentSummaryViewModel
{
    public int AssignmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string? CourseCode { get; set; }
    public DateTime Deadline { get; set; }
    public bool IsLate { get; set; }
    public bool HasSubmission { get; set; }
    public bool CanSubmit { get; set; }
    public string? Status { get; set; }
}
