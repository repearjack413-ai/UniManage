using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;

    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CourseListItemViewModel>> GetAvailableCoursesAsync()
    {
        var courses = await _context.Courses
            .Include(c => c.Lecturer)
            .Include(c => c.PrerequisiteCourse)
            .ToListAsync();

        var counts = await _context.Enrollments
            .Where(e => e.Status != EnrollmentStatus.Dropped)
            .GroupBy(e => e.CourseId)
            .Select(g => new { CourseId = g.Key, Count = g.Count() })
            .ToListAsync();

        return courses.Select(c =>
        {
            var enrolledCount = counts.FirstOrDefault(x => x.CourseId == c.CourseId)?.Count ?? 0;
            return new CourseListItemViewModel
            {
                CourseId = c.CourseId,
                CourseCode = c.CourseCode,
                CourseTitle = c.CourseTitle,
                LecturerName = c.Lecturer?.FullName ?? "Unassigned",
                Credits = c.Credits,
                Capacity = c.Capacity,
                EnrolledCount = enrolledCount,
                IsFull = enrolledCount >= c.Capacity,
                PrerequisiteTitle = c.PrerequisiteCourse?.CourseTitle
            };
        }).ToList();
    }

    public async Task<CourseDetailsViewModel?> GetCourseDetailsAsync(int courseId, string? studentId = null)
    {
        var course = await _context.Courses
            .Include(c => c.Lecturer)
            .Include(c => c.PrerequisiteCourse)
            .FirstOrDefaultAsync(c => c.CourseId == courseId);

        if (course is null)
        {
            return null;
        }

        var enrolledCount = await _context.Enrollments.CountAsync(e => e.CourseId == courseId && e.Status != EnrollmentStatus.Dropped);
        var canEnroll = enrolledCount < course.Capacity;
        var now = DateTime.UtcNow;
        var studentSubmissionIds = new HashSet<int>();
        string? message = null;

        if (!string.IsNullOrWhiteSpace(studentId))
        {
            studentSubmissionIds = await _context.AssignmentSubmissions
                .Where(s => s.StudentId == studentId)
                .Select(s => s.AssignmentId)
                .ToHashSetAsync();

            var existingEnrollment = await _context.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (existingEnrollment)
            {
                canEnroll = false;
                message = "You are already enrolled in this course.";
            }

            if (course.PrerequisiteCourseId.HasValue)
            {
                var prerequisiteCompleted = await _context.Enrollments.AnyAsync(e =>
                    e.StudentId == studentId &&
                    e.CourseId == course.PrerequisiteCourseId.Value &&
                    e.Status == EnrollmentStatus.Completed);

                if (!prerequisiteCompleted)
                {
                    canEnroll = false;
                    message = "You must complete the prerequisite course before enrolling.";
                }
            }

            if (enrolledCount >= course.Capacity)
            {
                canEnroll = false;
                message = "This course is full.";
            }
        }

        return new CourseDetailsViewModel
        {
            CourseId = course.CourseId,
            CourseCode = course.CourseCode,
            CourseTitle = course.CourseTitle,
            Description = course.Description,
            Credits = course.Credits,
            Capacity = course.Capacity,
            Semester = course.Semester,
            AcademicYear = course.AcademicYear,
            LecturerName = course.Lecturer?.FullName ?? "Unassigned",
            PrerequisiteTitle = course.PrerequisiteCourse?.CourseTitle,
            EnrolledCount = enrolledCount,
            CanEnroll = canEnroll,
            EnrollmentMessage = message,
            Assignments = await _context.Assignments
                .Where(a => a.CourseId == course.CourseId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AssignmentSummaryViewModel
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    CourseCode = a.Course!.CourseCode,
                    CourseTitle = a.Course!.CourseTitle,
                    Deadline = a.Deadline,
                    IsLate = now > a.Deadline,
                    HasSubmission = studentSubmissionIds.Contains(a.AssignmentId),
                    CanSubmit = !studentSubmissionIds.Contains(a.AssignmentId),
                    Status = studentSubmissionIds.Contains(a.AssignmentId)
                        ? "Submitted"
                        : (now > a.Deadline ? "Late available" : "Open")
                })
                .ToListAsync(),
            Materials = await _context.CourseMaterials
                .Where(m => m.CourseId == course.CourseId)
                .OrderByDescending(m => m.UploadedAt)
                .Select(m => $"{m.Title} | {m.FilePathOrUrl}")
                .ToListAsync()
        };
    }

    public Task<Course?> GetCourseAsync(int courseId)
    {
        return _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId);
    }

    public async Task<(bool Success, string Message)> CreateOrUpdateCourseAsync(CourseFormViewModel model)
    {
        var lecturer = await _context.Users.FirstOrDefaultAsync(u => u.Id == model.LecturerId);
        if (lecturer is null)
        {
            return (false, "Lecturer not found.");
        }

        if (lecturer.Role != Models.Enums.UserRole.Lecturer)
        {
            return (false, "Selected user is not a lecturer.");
        }

        var normalizedCode = model.CourseCode.Trim();
        var duplicateCodeExists = await _context.Courses.AnyAsync(c =>
            c.CourseCode == normalizedCode &&
            (!model.CourseId.HasValue || c.CourseId != model.CourseId.Value));
        if (duplicateCodeExists)
        {
            return (false, "A course with this code already exists.");
        }

        Course? prerequisite = null;
        if (model.PrerequisiteCourseId.HasValue)
        {
            prerequisite = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == model.PrerequisiteCourseId.Value);
            if (prerequisite is null)
            {
                return (false, "Prerequisite course not found.");
            }
        }

        if (model.CourseId.HasValue)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == model.CourseId.Value);
            if (course is null)
            {
                return (false, "Course not found.");
            }

            course.CourseCode = normalizedCode;
            course.CourseTitle = model.CourseTitle.Trim();
            course.Description = model.Description.Trim();
            course.Credits = model.Credits;
            course.Capacity = model.Capacity;
            course.Semester = model.Semester.Trim();
            course.AcademicYear = model.AcademicYear.Trim();
            course.LecturerId = model.LecturerId;
            course.PrerequisiteCourseId = prerequisite?.CourseId;
            course.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var course = new Course
            {
                CourseCode = normalizedCode,
                CourseTitle = model.CourseTitle.Trim(),
                Description = model.Description.Trim(),
                Credits = model.Credits,
                Capacity = model.Capacity,
                Semester = model.Semester.Trim(),
                AcademicYear = model.AcademicYear.Trim(),
                LecturerId = model.LecturerId,
                PrerequisiteCourseId = prerequisite?.CourseId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
        }

        await _context.SaveChangesAsync();
        return (true, "Course saved successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteCourseAsync(int courseId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == courseId);
        if (course is null)
        {
            return (false, "Course not found.");
        }

        var hasDependencies = await _context.Enrollments.AnyAsync(e => e.CourseId == courseId)
            || await _context.Assignments.AnyAsync(a => a.CourseId == courseId)
            || await _context.CourseMaterials.AnyAsync(m => m.CourseId == courseId);

        if (hasDependencies)
        {
            return (false, "Remove enrollments, assignments, and materials before deleting this course.");
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return (true, "Course deleted successfully.");
    }
}
