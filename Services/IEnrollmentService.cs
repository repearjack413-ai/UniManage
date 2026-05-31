using UniManage.ViewModels;

namespace UniManage.Services;

public interface IEnrollmentService
{
    Task<EnrollmentResultViewModel> EnrollStudentAsync(string studentId, int courseId);
}
