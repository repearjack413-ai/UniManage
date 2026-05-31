namespace UniManage.ViewModels;

public class CourseListItemViewModel
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string LecturerName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int Capacity { get; set; }
    public int EnrolledCount { get; set; }
    public bool IsFull { get; set; }
    public string? PrerequisiteTitle { get; set; }
}
