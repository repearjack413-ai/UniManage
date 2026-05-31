using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly ApplicationDbContext _context;

    public EnrollmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EnrollmentResultViewModel> EnrollStudentAsync(string studentId, int courseId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId);
        if (course is null)
        {
            return new EnrollmentResultViewModel { Success = false, Message = "Course not found." };
        }

        if (await _context.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId))
        {
            return new EnrollmentResultViewModel { Success = false, Message = "You are already enrolled in this course." };
        }

        var enrolledCount = await _context.Enrollments.CountAsync(e => e.CourseId == courseId && e.Status != EnrollmentStatus.Dropped);
        if (enrolledCount >= course.Capacity)
        {
            return new EnrollmentResultViewModel { Success = false, Message = "This course is full." };
        }

        if (course.PrerequisiteCourseId.HasValue)
        {
            var prerequisiteCompleted = await _context.Enrollments.AnyAsync(e =>
                e.StudentId == studentId &&
                e.CourseId == course.PrerequisiteCourseId.Value &&
                e.Status == EnrollmentStatus.Completed);

            if (!prerequisiteCompleted)
            {
                return new EnrollmentResultViewModel { Success = false, Message = "You must complete the prerequisite course before enrolling." };
            }
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow,
            Status = EnrollmentStatus.Active
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return new EnrollmentResultViewModel { Success = true, Message = "Enrollment completed successfully." };
    }
}
