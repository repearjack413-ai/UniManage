using UniManage.ViewModels;
using UniManage.Models;

namespace UniManage.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseListItemViewModel>> GetAvailableCoursesAsync();
    Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int courseId, string? studentId = null);
    Task<Course?> GetCourseAsync(int courseId);
    Task<(bool Success, string Message)> CreateOrUpdateCourseAsync(CourseFormViewModel model);
    Task<(bool Success, string Message)> DeleteCourseAsync(int courseId);
}
