using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize(Roles = UserRole.Admin)]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.FullName)
            .Select(u => new UsersIndexItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                Department = u.Department,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return View(users);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(new UserEditViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = user.Role ?? UserRole.Student,
            StudentNumber = user.StudentNumber,
            LecturerNumber = user.LecturerNumber,
            Department = user.Department,
            Roles = BuildRoles(user.Role)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserEditViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.Roles = BuildRoles(model.Role);
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.UserName = model.Email.Trim();
        user.Role = model.Role;
        user.StudentNumber = model.Role == UserRole.Student ? model.StudentNumber?.Trim() : null;
        user.LecturerNumber = model.Role == UserRole.Lecturer ? model.LecturerNumber?.Trim() : null;
        user.Department = model.Department?.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.Roles = BuildRoles(model.Role);
            return View(model);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
        }

        await _userManager.AddToRoleAsync(user, model.Role);
        TempData["StatusMessage"] = "User updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var hasRelatedData = await _context.Courses.AnyAsync(c => c.LecturerId == id)
            || await _context.Enrollments.AnyAsync(e => e.StudentId == id)
            || await _context.CourseMaterials.AnyAsync(m => m.LecturerId == id)
            || await _context.Assignments.AnyAsync(a => a.LecturerId == id)
            || await _context.AssignmentSubmissions.AnyAsync(s => s.StudentId == id)
            || await _context.Messages.AnyAsync(m => m.SenderId == id || m.ReceiverId == id)
            || await _context.SystemLogs.AnyAsync(l => l.UserId == id);

        if (hasRelatedData)
        {
            TempData["StatusMessage"] = "This user cannot be deleted because they have related academic records.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        TempData["StatusMessage"] = result.Succeeded ? "User deleted successfully." : string.Join("; ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(Index));
    }

    private static IEnumerable<SelectListItem> BuildRoles(string? selectedRole)
    {
        return new[]
        {
            new SelectListItem(UserRole.Admin, UserRole.Admin, selectedRole == UserRole.Admin),
            new SelectListItem(UserRole.Lecturer, UserRole.Lecturer, selectedRole == UserRole.Lecturer),
            new SelectListItem(UserRole.Student, UserRole.Student, selectedRole == UserRole.Student)
        };
    }
}
