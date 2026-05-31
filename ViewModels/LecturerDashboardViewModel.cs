namespace UniManage.ViewModels;

public class LecturerDashboardViewModel
{
    public string LecturerName { get; set; } = string.Empty;
    public int CourseCount { get; set; }
    public int MaterialCount { get; set; }
    public int AssignmentCount { get; set; }
    public int SubmissionCount { get; set; }
    public int GradedCount { get; set; }
    public IReadOnlyList<CourseSummaryViewModel> Courses { get; set; } = Array.Empty<CourseSummaryViewModel>();
    public IReadOnlyList<MessageSummaryViewModel> Messages { get; set; } = Array.Empty<MessageSummaryViewModel>();
}
