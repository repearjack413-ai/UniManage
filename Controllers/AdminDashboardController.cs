using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize(Roles = UserRole.Admin)]
public class AdminDashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminDashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            StudentCount = await _context.Users.CountAsync(u => u.Role == UserRole.Student),
            LecturerCount = await _context.Users.CountAsync(u => u.Role == UserRole.Lecturer),
            CourseCount = await _context.Courses.CountAsync(),
            EnrollmentCount = await _context.Enrollments.CountAsync(),
            AssignmentCount = await _context.Assignments.CountAsync(),
            SubmissionCount = await _context.AssignmentSubmissions.CountAsync(),
            RecentLogs = await _context.SystemLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(5)
                .Select(l => new SystemLogItemViewModel
                {
                    Action = l.Action,
                    Details = l.Details,
                    CreatedAt = l.CreatedAt
                })
                .ToListAsync()
        };

        return View(model);
    }
}
