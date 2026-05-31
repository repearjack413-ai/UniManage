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
public class AssignmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAssignmentService _assignmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AssignmentsController(ApplicationDbContext context, IAssignmentService assignmentService, UserManager<ApplicationUser> userManager)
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

        var assignments = await _assignmentService.GetLecturerAssignmentsAsync(user.Id);

        return View(assignments);
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> Mine()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var assignments = await _assignmentService.GetStudentAssignmentsAsync(user.Id);
        var submittedAssignmentIds = await _context.AssignmentSubmissions
            .Where(s => s.StudentId == user.Id)
            .Select(s => s.AssignmentId)
            .ToHashSetAsync();

        var model = assignments.Select(assignment => new AssignmentSummaryViewModel
        {
            AssignmentId = assignment.AssignmentId,
            Title = assignment.Title,
            CourseCode = assignment.Course?.CourseCode,
            CourseTitle = assignment.Course?.CourseTitle ?? string.Empty,
            Deadline = assignment.Deadline,
            IsLate = DateTime.UtcNow > assignment.Deadline,
            HasSubmission = submittedAssignmentIds.Contains(assignment.AssignmentId),
            CanSubmit = !submittedAssignmentIds.Contains(assignment.AssignmentId),
            Status = submittedAssignmentIds.Contains(assignment.AssignmentId)
                ? "Submitted"
                : (DateTime.UtcNow > assignment.Deadline ? "Late available" : "Open")
        }).ToList();

        return View(model);
    }

    [Authorize(Roles = UserRole.Lecturer)]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var courses = await _context.Courses
            .Where(c => c.LecturerId == user.Id)
            .OrderBy(c => c.CourseCode)
            .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
            .ToListAsync();

        return View(new AssignmentFormViewModel { Courses = courses });
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AssignmentFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            model.Courses = await _context.Courses
                .Where(c => c.LecturerId == user.Id)
                .OrderBy(c => c.CourseCode)
                .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
                .ToListAsync();
            return View(model);
        }

        var result = await _assignmentService.CreateOrUpdateAssignmentAsync(user.Id, model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRole.Lecturer)]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var assignment = await _assignmentService.GetLecturerAssignmentAsync(id, user.Id);
        if (assignment is null)
        {
            return NotFound();
        }

        var model = new AssignmentFormViewModel
        {
            AssignmentId = assignment.AssignmentId,
            CourseId = assignment.CourseId,
            Title = assignment.Title,
            Description = assignment.Description,
            Deadline = assignment.Deadline,
            TotalMarks = assignment.TotalMarks,
            Courses = await _context.Courses
                .Where(c => c.LecturerId == user.Id)
                .OrderBy(c => c.CourseCode)
                .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
                .ToListAsync()
        };

        return View("Create", model);
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AssignmentFormViewModel model)
    {
        return await Create(model);
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var result = await _assignmentService.DeleteAssignmentAsync(user.Id, id);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
