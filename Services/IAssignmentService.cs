using UniManage.Models;
using UniManage.ViewModels;

namespace UniManage.Services;

public interface IAssignmentService
{
    Task<IReadOnlyList<Assignment>> GetLecturerAssignmentsAsync(string lecturerId);
    Task<IReadOnlyList<Assignment>> GetStudentAssignmentsAsync(string studentId);
    Task<Assignment?> GetLecturerAssignmentAsync(int assignmentId, string lecturerId);
    Task<Assignment?> GetAssignmentForStudentAsync(int assignmentId, string studentId);
    Task<bool> StudentIsEnrolledAsync(string studentId, int courseId);
    Task<bool> IsPrerequisiteSatisfiedAsync(string studentId, int courseId);
    Task<bool> HasStudentSubmittedAsync(string studentId, int assignmentId);
    Task<bool> CanStudentSubmitAsync(string studentId, int assignmentId);
    Task<(bool Success, string Message)> CreateOrUpdateAssignmentAsync(string lecturerId, AssignmentFormViewModel model);
    Task<(bool Success, string Message)> DeleteAssignmentAsync(string lecturerId, int assignmentId);
    Task<(bool Success, string Message)> SubmitAssignmentAsync(string studentId, SubmissionFormViewModel model);
    Task<(bool Success, string Message)> GradeSubmissionAsync(string lecturerId, GradeSubmissionViewModel model);
}
