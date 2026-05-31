namespace UniManage.ViewModels;

public class CourseSummaryViewModel
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string? LecturerName { get; set; }
    public string? Semester { get; set; }
    public string? AcademicYear { get; set; }
}
