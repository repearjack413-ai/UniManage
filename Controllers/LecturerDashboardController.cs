using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize(Roles = UserRole.Lecturer)]
public class LecturerDashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public LecturerDashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

        var courses = await _context.Courses
            .Where(c => c.LecturerId == user.Id)
            .Include(c => c.Lecturer)
            .Select(c => new CourseSummaryViewModel
            {
                CourseId = c.CourseId,
                CourseCode = c.CourseCode,
                CourseTitle = c.CourseTitle,
                LecturerName = c.Lecturer != null ? c.Lecturer.FullName : null,
                Semester = c.Semester,
                AcademicYear = c.AcademicYear
            })
            .ToListAsync();

        var courseIds = courses.Select(c => c.CourseId).ToList();
        var assignmentIds = await _context.Assignments
            .Where(a => courseIds.Contains(a.CourseId))
            .Select(a => a.AssignmentId)
            .ToListAsync();

        var model = new LecturerDashboardViewModel
        {
            LecturerName = user.FullName,
            CourseCount = courses.Count,
            MaterialCount = await _context.CourseMaterials.CountAsync(m => courseIds.Contains(m.CourseId)),
            AssignmentCount = assignmentIds.Count,
            SubmissionCount = await _context.AssignmentSubmissions.CountAsync(s => assignmentIds.Contains(s.AssignmentId)),
            GradedCount = await _context.AssignmentSubmissions
                .CountAsync(s => assignmentIds.Contains(s.AssignmentId) && s.Status == Models.Enums.SubmissionStatus.Graded),
            Courses = courses,
            Messages = await _context.Messages
                .Where(m => m.ReceiverId == user.Id || m.SenderId == user.Id)
                .OrderByDescending(m => m.SentAt)
                .Take(5)
                .Select(m => new MessageSummaryViewModel
                {
                    MessageId = m.MessageId,
                    Subject = m.Subject,
                    SenderOrReceiver = m.SenderId == user.Id ? "To student" : "From student",
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .ToListAsync()
        };

        return View(model);
    }
}
