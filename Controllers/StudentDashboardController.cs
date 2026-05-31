using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize(Roles = UserRole.Student)]
public class StudentDashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentDashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var enrollments = await _context.Enrollments
            .Where(e => e.StudentId == user.Id)
            .Include(e => e.Course!)
            .ThenInclude(c => c.Lecturer)
            .ToListAsync();

        var submissions = await _context.AssignmentSubmissions
            .Where(s => s.StudentId == user.Id)
            .ToListAsync();
        var submissionLookup = submissions.Select(s => s.AssignmentId).ToHashSet();
        var now = DateTime.UtcNow;

        var assignmentRows = await _context.Assignments
            .Where(a => enrollments.Select(e => e.CourseId).Contains(a.CourseId))
            .OrderBy(a => a.Deadline)
            .Take(5)
            .Include(a => a.Course)
            .ToListAsync();

        var upcomingAssignments = assignmentRows.Select(a => new AssignmentSummaryViewModel
        {
            AssignmentId = a.AssignmentId,
            Title = a.Title,
            CourseCode = a.Course?.CourseCode ?? string.Empty,
            CourseTitle = a.Course?.CourseTitle ?? string.Empty,
            Deadline = a.Deadline,
            IsLate = now > a.Deadline,
            HasSubmission = submissionLookup.Contains(a.AssignmentId),
            CanSubmit = !submissionLookup.Contains(a.AssignmentId),
            Status = submissionLookup.Contains(a.AssignmentId)
                ? "Submitted"
                : (now > a.Deadline ? "Late available" : "Pending")
        }).ToList();

        var model = new StudentDashboardViewModel
        {
            StudentName = user.FullName,
            EnrolledCourseCount = enrollments.Count,
            UpcomingDeadlineCount = upcomingAssignments.Count,
            SubmittedCount = submissions.Count,
            GradedCount = submissions.Count(s => s.Status == Models.Enums.SubmissionStatus.Graded),
            EnrolledCourses = enrollments.Select(e => new CourseSummaryViewModel
            {
                CourseId = e.CourseId,
                CourseCode = e.Course?.CourseCode ?? string.Empty,
                CourseTitle = e.Course?.CourseTitle ?? string.Empty,
                LecturerName = e.Course?.Lecturer?.FullName,
                Semester = e.Course?.Semester,
                AcademicYear = e.Course?.AcademicYear
            }).ToList(),
            UpcomingAssignments = upcomingAssignments,
            Messages = await _context.Messages
                .Where(m => m.ReceiverId == user.Id || m.SenderId == user.Id)
                .OrderByDescending(m => m.SentAt)
                .Take(5)
                .Select(m => new MessageSummaryViewModel
                {
                    MessageId = m.MessageId,
                    Subject = m.Subject,
                    SenderOrReceiver = m.SenderId == user.Id ? "To lecturer" : "From lecturer",
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .ToListAsync()
        };

        return View(model);
    }
}
