using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Services;

public class AssignmentService : IAssignmentService
{
    private readonly ApplicationDbContext _context;

    public AssignmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Assignment>> GetLecturerAssignmentsAsync(string lecturerId)
    {
        return await _context.Assignments
            .Where(a => a.LecturerId == lecturerId)
            .Include(a => a.Course)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Assignment>> GetStudentAssignmentsAsync(string studentId)
    {
        var courseIds = await _context.Enrollments
            .Where(e => e.StudentId == studentId && e.Status != EnrollmentStatus.Dropped)
            .Select(e => e.CourseId)
            .ToListAsync();

        return await _context.Assignments
            .Where(a => courseIds.Contains(a.CourseId))
            .Include(a => a.Course)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public Task<Assignment?> GetLecturerAssignmentAsync(int assignmentId, string lecturerId)
    {
        return _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && a.LecturerId == lecturerId);
    }

    public async Task<Assignment?> GetAssignmentForStudentAsync(int assignmentId, string studentId)
    {
        var courseIds = await _context.Enrollments
            .Where(e => e.StudentId == studentId && e.Status != EnrollmentStatus.Dropped)
            .Select(e => e.CourseId)
            .ToListAsync();

        return await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && courseIds.Contains(a.CourseId));
    }

    public async Task<bool> StudentIsEnrolledAsync(string studentId, int courseId)
    {
        return await _context.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId && e.Status != EnrollmentStatus.Dropped);
    }

    public async Task<bool> IsPrerequisiteSatisfiedAsync(string studentId, int courseId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId);
        if (course?.PrerequisiteCourseId is null)
        {
            return true;
        }

        return await _context.Enrollments.AnyAsync(e =>
            e.StudentId == studentId &&
            e.CourseId == course.PrerequisiteCourseId.Value &&
            e.Status == EnrollmentStatus.Completed);
    }

    public async Task<bool> HasStudentSubmittedAsync(string studentId, int assignmentId)
    {
        return await _context.AssignmentSubmissions.AnyAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId);
    }

    public async Task<bool> CanStudentSubmitAsync(string studentId, int assignmentId)
    {
        var assignment = await _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);
        if (assignment is null)
        {
            return false;
        }

        return await StudentIsEnrolledAsync(studentId, assignment.CourseId) && !await HasStudentSubmittedAsync(studentId, assignmentId);
    }

    public async Task<(bool Success, string Message)> CreateOrUpdateAssignmentAsync(string lecturerId, AssignmentFormViewModel model)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == model.CourseId && c.LecturerId == lecturerId);
        if (course is null)
        {
            return (false, "You can only manage assignments for your own courses.");
        }

        if (!model.AssignmentId.HasValue && model.Deadline <= DateTime.UtcNow)
        {
            return (false, "The assignment deadline must be in the future.");
        }

        if (model.AssignmentId.HasValue)
        {
            var assignment = await _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == model.AssignmentId.Value && a.LecturerId == lecturerId);
            if (assignment is null)
            {
                return (false, "Assignment not found.");
            }

            assignment.CourseId = model.CourseId;
            assignment.Title = model.Title.Trim();
            assignment.Description = model.Description.Trim();
            assignment.Deadline = model.Deadline;
            assignment.TotalMarks = model.TotalMarks;
            assignment.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var assignment = new Assignment
            {
                CourseId = model.CourseId,
                LecturerId = lecturerId,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Deadline = model.Deadline,
                TotalMarks = model.TotalMarks,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Assignments.Add(assignment);
        }

        await _context.SaveChangesAsync();
        return (true, "Assignment saved successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteAssignmentAsync(string lecturerId, int assignmentId)
    {
        var assignment = await _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == assignmentId && a.LecturerId == lecturerId);
        if (assignment is null)
        {
            return (false, "Assignment not found.");
        }

        _context.Assignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return (true, "Assignment deleted.");
    }

    public async Task<(bool Success, string Message)> SubmitAssignmentAsync(string studentId, SubmissionFormViewModel model)
    {
        var assignment = await _context.Assignments.Include(a => a.Course).FirstOrDefaultAsync(a => a.AssignmentId == model.AssignmentId);
        if (assignment is null)
        {
            return (false, "Assignment not found.");
        }

        if (!await StudentIsEnrolledAsync(studentId, assignment.CourseId))
        {
            return (false, "You are not enrolled in the course for this assignment.");
        }

        var existing = await _context.AssignmentSubmissions.FirstOrDefaultAsync(s => s.AssignmentId == model.AssignmentId && s.StudentId == studentId);
        if (existing is not null)
        {
            return (false, "You have already submitted this assignment. Resubmission is not allowed.");
        }

        var isLate = DateTime.UtcNow > assignment.Deadline;

        var submission = new AssignmentSubmission
        {
            AssignmentId = model.AssignmentId,
            StudentId = studentId,
            SubmissionText = model.SubmissionText.Trim(),
            FilePath = string.IsNullOrWhiteSpace(model.FilePath) ? null : model.FilePath.Trim(),
            SubmittedAt = DateTime.UtcNow,
            IsLate = isLate,
            Status = SubmissionStatus.Submitted
        };

        _context.AssignmentSubmissions.Add(submission);

        await _context.SaveChangesAsync();
        return (true, isLate ? "Submission saved. It was submitted late." : "Submission saved successfully.");
    }

    public async Task<(bool Success, string Message)> GradeSubmissionAsync(string lecturerId, GradeSubmissionViewModel model)
    {
        var submission = await _context.AssignmentSubmissions
            .Include(s => s.Assignment!)
            .ThenInclude(a => a.Course)
            .FirstOrDefaultAsync(s => s.SubmissionId == model.SubmissionId);

        if (submission?.Assignment is null || submission.Assignment.Course is null)
        {
            return (false, "Submission not found.");
        }

        if (submission.Assignment.LecturerId != lecturerId)
        {
            return (false, "You can only grade submissions for your own courses.");
        }

        if (model.MarksAwarded < 0 || model.MarksAwarded > submission.Assignment.TotalMarks)
        {
            return (false, "Marks must be between 0 and the assignment total marks.");
        }

        submission.MarksAwarded = model.MarksAwarded;
        submission.Feedback = string.IsNullOrWhiteSpace(model.Feedback) ? null : model.Feedback.Trim();
        submission.GradedAt = DateTime.UtcNow;
        submission.Status = SubmissionStatus.Graded;

        var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e =>
            e.StudentId == submission.StudentId &&
            e.CourseId == submission.Assignment.CourseId);

        if (enrollment is not null)
        {
            enrollment.FinalGrade = model.MarksAwarded;
        }

        await _context.SaveChangesAsync();
        return (true, "Submission graded successfully.");
    }
}
