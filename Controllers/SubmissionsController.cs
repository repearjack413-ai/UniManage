using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.Services;
using UniManage.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.Controllers;

[Authorize]
public class SubmissionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAssignmentService _assignmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public SubmissionsController(ApplicationDbContext context, IAssignmentService assignmentService, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _assignmentService = assignmentService;
        _userManager = userManager;
    }

    [Authorize(Roles = UserRole.Lecturer)]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var assignmentIds = await _context.Assignments
            .Where(a => a.LecturerId == user.Id)
            .Select(a => a.AssignmentId)
            .ToListAsync();

        var submissions = await _context.AssignmentSubmissions
            .Where(s => assignmentIds.Contains(s.AssignmentId))
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();

        return View(submissions);
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> Mine()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var submissions = await _context.AssignmentSubmissions
            .Where(s => s.StudentId == user.Id)
            .Include(s => s.Assignment!)
            .ThenInclude(a => a.Course)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();

        return View(submissions);
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> MyGrades()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var submissions = await _context.AssignmentSubmissions
            .Where(s => s.StudentId == user.Id && s.Status == Models.Enums.SubmissionStatus.Graded)
            .Include(s => s.Assignment!)
            .ThenInclude(a => a.Course)
            .OrderByDescending(s => s.GradedAt)
            .ToListAsync();

        return View(submissions);
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> Submit(int assignmentId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var assignment = await _assignmentService.GetAssignmentForStudentAsync(assignmentId, user.Id);
        if (assignment is null)
        {
            return Forbid();
        }

        if (!await _assignmentService.CanStudentSubmitAsync(user.Id, assignmentId))
        {
            TempData["StatusMessage"] = "You have already submitted this assignment.";
            return RedirectToAction(nameof(Mine));
        }

        return View(new SubmissionFormViewModel
        {
            AssignmentId = assignmentId
        });
    }

    [Authorize(Roles = UserRole.Student)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(SubmissionFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _assignmentService.SubmitAssignmentAsync(user.Id, model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = UserRole.Lecturer)]
    public async Task<IActionResult> Grade(int id)
    {
        var submission = await _context.AssignmentSubmissions
            .Include(s => s.Assignment!)
            .ThenInclude(a => a.Course)
            .Include(s => s.Student)
            .FirstOrDefaultAsync(s => s.SubmissionId == id);

        if (submission is null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null || submission.Assignment?.LecturerId != user.Id)
        {
            return Forbid();
        }

        return View(new GradeSubmissionViewModel
        {
            SubmissionId = submission.SubmissionId,
            MarksAwarded = submission.MarksAwarded ?? 0
        });
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Grade(GradeSubmissionViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _assignmentService.GradeSubmissionAsync(user.Id, model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
