namespace UniManage.ViewModels;

public class CourseDetailsViewModel
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int Capacity { get; set; }
    public string Semester { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string LecturerName { get; set; } = string.Empty;
    public string? PrerequisiteTitle { get; set; }
    public int EnrolledCount { get; set; }
    public bool CanEnroll { get; set; }
    public string? EnrollmentMessage { get; set; }
    public IReadOnlyList<AssignmentSummaryViewModel> Assignments { get; set; } = Array.Empty<AssignmentSummaryViewModel>();
    public IReadOnlyList<string> Materials { get; set; } = Array.Empty<string>();
}
