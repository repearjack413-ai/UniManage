using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using System.Text;

namespace UniManage.Controllers;

[Authorize(Roles = $"{UserRole.Admin},{UserRole.Lecturer}")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReportsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

        var isAdmin = await _userManager.IsInRoleAsync(user, UserRole.Admin);

        if (isAdmin)
        {
            ViewBag.ReportScope = "System Overview";
            ViewBag.CourseCount = await _context.Courses.CountAsync();
            ViewBag.StudentCount = await _context.Users.CountAsync(u => u.Role == UserRole.Student);
            ViewBag.LecturerCount = await _context.Users.CountAsync(u => u.Role == UserRole.Lecturer);
            ViewBag.EnrollmentCount = await _context.Enrollments.CountAsync();
            ViewBag.SubmissionCount = await _context.AssignmentSubmissions.CountAsync();
            ViewBag.GradedCount = await _context.AssignmentSubmissions.CountAsync(s => s.Status == SubmissionStatus.Graded);
            ViewBag.TopCourses = await _context.Courses
                .Select(c => new
                {
                    c.CourseCode,
                    c.CourseTitle,
                    EnrollmentCount = c.Enrollments.Count,
                    AssignmentCount = c.Assignments.Count
                })
                .OrderByDescending(c => c.EnrollmentCount)
                .Take(5)
                .ToListAsync();
        }
        else
        {
            var courseIds = await _context.Courses
                .Where(c => c.LecturerId == user.Id)
                .Select(c => c.CourseId)
                .ToListAsync();

            var assignmentIds = await _context.Assignments
                .Where(a => courseIds.Contains(a.CourseId))
                .Select(a => a.AssignmentId)
                .ToListAsync();

            ViewBag.ReportScope = "Lecturer Workload";
            ViewBag.CourseCount = courseIds.Count;
            ViewBag.StudentCount = await _context.Enrollments.CountAsync(e => courseIds.Contains(e.CourseId));
            ViewBag.LecturerCount = 1;
            ViewBag.EnrollmentCount = await _context.Enrollments.CountAsync(e => courseIds.Contains(e.CourseId));
            ViewBag.SubmissionCount = await _context.AssignmentSubmissions.CountAsync(s => assignmentIds.Contains(s.AssignmentId));
            ViewBag.GradedCount = await _context.AssignmentSubmissions.CountAsync(s => assignmentIds.Contains(s.AssignmentId) && s.Status == SubmissionStatus.Graded);
            ViewBag.TopCourses = await _context.Courses
                .Where(c => courseIds.Contains(c.CourseId))
                .Select(c => new
                {
                    c.CourseCode,
                    c.CourseTitle,
                    EnrollmentCount = c.Enrollments.Count,
                    AssignmentCount = c.Assignments.Count
                })
                .OrderByDescending(c => c.EnrollmentCount)
                .ToListAsync();
        }

        return View();
    }

    public async Task<IActionResult> ExportCsv()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var isAdmin = await _userManager.IsInRoleAsync(user, UserRole.Admin);
        var query = _context.Courses.AsQueryable();
        if (!isAdmin)
        {
            query = query.Where(c => c.LecturerId == user.Id);
        }

        var rows = await query
            .Select(c => new
            {
                c.CourseCode,
                c.CourseTitle,
                EnrollmentCount = c.Enrollments.Count,
                AssignmentCount = c.Assignments.Count
            })
            .OrderByDescending(c => c.EnrollmentCount)
            .ToListAsync();

        var csv = new StringBuilder();
        csv.AppendLine("CourseCode,CourseTitle,EnrollmentCount,AssignmentCount");
        foreach (var row in rows)
        {
            csv.AppendLine($"{Escape(row.CourseCode)},{Escape(row.CourseTitle)},{row.EnrollmentCount},{row.AssignmentCount}");
        }

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "unimanage-report.csv");
    }

    private static string Escape(string value)
    {
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
