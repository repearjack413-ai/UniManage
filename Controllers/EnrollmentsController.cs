using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;

namespace UniManage.Controllers;

[Authorize]
public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EnrollmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> MyCourses()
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

        return View(enrollments);
    }

    [Authorize(Roles = UserRole.Admin)]
    public async Task<IActionResult> Index()
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course!)
            .ThenInclude(c => c.Lecturer)
            .OrderByDescending(e => e.EnrollmentDate)
            .ToListAsync();

        return View(enrollments);
    }
}
