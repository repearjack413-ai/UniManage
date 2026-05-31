namespace UniManage.ViewModels;

public class StudentDashboardViewModel
{
    public string StudentName { get; set; } = string.Empty;
    public int EnrolledCourseCount { get; set; }
    public int UpcomingDeadlineCount { get; set; }
    public int SubmittedCount { get; set; }
    public int GradedCount { get; set; }
    public IReadOnlyList<CourseSummaryViewModel> EnrolledCourses { get; set; } = Array.Empty<CourseSummaryViewModel>();
    public IReadOnlyList<AssignmentSummaryViewModel> UpcomingAssignments { get; set; } = Array.Empty<AssignmentSummaryViewModel>();
    public IReadOnlyList<MessageSummaryViewModel> Messages { get; set; } = Array.Empty<MessageSummaryViewModel>();
}
