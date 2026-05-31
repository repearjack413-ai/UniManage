using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.Controllers;

[Authorize]
public class MaterialsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MaterialsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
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

        var materials = await _context.CourseMaterials
            .Where(m => m.LecturerId == user.Id)
            .Include(m => m.Course)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return View(materials);
    }

    [Authorize(Roles = UserRole.Lecturer)]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        return View(await BuildViewModelAsync(new MaterialFormViewModel()));
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaterialFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(model));
        }

        var ownsCourse = await _context.Courses.AnyAsync(c => c.CourseId == model.CourseId && c.LecturerId == user.Id);
        if (!ownsCourse)
        {
            ModelState.AddModelError(nameof(model.CourseId), "You can only upload materials for your own courses.");
            return View(await BuildViewModelAsync(model));
        }

        var material = new CourseMaterial
        {
            CourseId = model.CourseId,
            LecturerId = user.Id,
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            FilePathOrUrl = model.FilePathOrUrl.Trim(),
            UploadedAt = DateTime.UtcNow
        };

        _context.CourseMaterials.Add(material);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Material uploaded successfully.";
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

        var material = await _context.CourseMaterials.FirstOrDefaultAsync(m => m.MaterialId == id && m.LecturerId == user.Id);
        if (material is null)
        {
            return NotFound();
        }

        return View("Create", await BuildViewModelAsync(new MaterialFormViewModel
        {
            MaterialId = material.MaterialId,
            CourseId = material.CourseId,
            Title = material.Title,
            Description = material.Description,
            FilePathOrUrl = material.FilePathOrUrl
        }));
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MaterialFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View("Create", await BuildViewModelAsync(model));
        }

        var material = await _context.CourseMaterials.FirstOrDefaultAsync(m => m.MaterialId == model.MaterialId && m.LecturerId == user.Id);
        if (material is null)
        {
            return NotFound();
        }

        var ownsCourse = await _context.Courses.AnyAsync(c => c.CourseId == model.CourseId && c.LecturerId == user.Id);
        if (!ownsCourse)
        {
            ModelState.AddModelError(nameof(model.CourseId), "You can only upload materials for your own courses.");
            return View("Create", await BuildViewModelAsync(model));
        }

        material.CourseId = model.CourseId;
        material.Title = model.Title.Trim();
        material.Description = model.Description?.Trim();
        material.FilePathOrUrl = model.FilePathOrUrl.Trim();

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Material updated successfully.";
        return RedirectToAction(nameof(Index));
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

        var material = await _context.CourseMaterials.FirstOrDefaultAsync(m => m.MaterialId == id && m.LecturerId == user.Id);
        if (material is null)
        {
            return NotFound();
        }

        _context.CourseMaterials.Remove(material);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Material deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<MaterialFormViewModel> BuildViewModelAsync(MaterialFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return model;
        }

        model.Courses = await _context.Courses
            .Where(c => c.LecturerId == user.Id)
            .OrderBy(c => c.CourseCode)
            .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
            .ToListAsync();

        return model;
    }
}
