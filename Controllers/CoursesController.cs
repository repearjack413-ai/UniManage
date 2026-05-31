using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.Services;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly ICourseService _courseService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CoursesController(ICourseService courseService, IEnrollmentService enrollmentService, UserManager<ApplicationUser> userManager)
    {
        _courseService = courseService;
        _enrollmentService = enrollmentService;
        _userManager = userManager;
    }

    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Lecturer}")]
    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.GetAvailableCoursesAsync();
        return View(courses);
    }

    [Authorize(Roles = UserRole.Student)]
    public async Task<IActionResult> Browse()
    {
        var courses = await _courseService.GetAvailableCoursesAsync();
        return View(courses);
    }

    [Authorize]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _courseService.GetCourseDetailsAsync(id, user?.Id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = UserRole.Admin)]
    public async Task<IActionResult> Create()
    {
        return View(await BuildCourseFormViewModelAsync(new CourseFormViewModel()));
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildCourseFormViewModelAsync(model));
        }

        var result = await _courseService.CreateOrUpdateCourseAsync(model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRole.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courseService.GetCourseAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        var model = new CourseFormViewModel
        {
            CourseId = course.CourseId,
            CourseCode = course.CourseCode,
            CourseTitle = course.CourseTitle,
            Description = course.Description,
            Credits = course.Credits,
            Capacity = course.Capacity,
            Semester = course.Semester,
            AcademicYear = course.AcademicYear,
            LecturerId = course.LecturerId,
            PrerequisiteCourseId = course.PrerequisiteCourseId
        };

        return View("Create", await BuildCourseFormViewModelAsync(model));
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CourseFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", await BuildCourseFormViewModelAsync(model));
        }

        var result = await _courseService.CreateOrUpdateCourseAsync(model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _courseService.DeleteCourseAsync(id);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRole.Student)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var result = await _enrollmentService.EnrollStudentAsync(user.Id, id);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<CourseFormViewModel> BuildCourseFormViewModelAsync(CourseFormViewModel model)
    {
        var availableCourses = await _courseService.GetAvailableCoursesAsync();

        model.Lecturers = await _userManager.Users
            .Where(u => u.Role == UserRole.Lecturer)
            .OrderBy(u => u.FullName)
            .Select(u => new SelectListItem(u.FullName, u.Id))
            .ToListAsync();

        model.Prerequisites = availableCourses
            .Select(c => new SelectListItem($"{c.CourseCode} - {c.CourseTitle}", c.CourseId.ToString()))
            .ToList();

        return model;
    }
}
