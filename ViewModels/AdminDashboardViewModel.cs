namespace UniManage.ViewModels;

public class AdminDashboardViewModel
{
    public int StudentCount { get; set; }
    public int LecturerCount { get; set; }
    public int CourseCount { get; set; }
    public int EnrollmentCount { get; set; }
    public int AssignmentCount { get; set; }
    public int SubmissionCount { get; set; }
    public IReadOnlyList<SystemLogItemViewModel> RecentLogs { get; set; } = Array.Empty<SystemLogItemViewModel>();
}
