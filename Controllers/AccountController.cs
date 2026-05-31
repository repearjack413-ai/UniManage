using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (await _userManager.IsInRoleAsync(user, UserRole.Admin))
        {
            return RedirectToAction("Index", "AdminDashboard");
        }

        if (await _userManager.IsInRoleAsync(user, UserRole.Lecturer))
        {
            return RedirectToAction("Index", "LecturerDashboard");
        }

        return RedirectToAction("Index", "StudentDashboard");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        ViewBag.Roles = new[] { UserRole.Student, UserRole.Lecturer };
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        ViewBag.Roles = new[] { UserRole.Student, UserRole.Lecturer };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.SelectedRole is not (UserRole.Student or UserRole.Lecturer))
        {
            ModelState.AddModelError(nameof(model.SelectedRole), "Only Student or Lecturer registration is allowed.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            Role = model.SelectedRole,
            StudentNumber = model.StudentNumber,
            LecturerNumber = model.LecturerNumber,
            Department = model.Department,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.SelectedRole);
        await _signInManager.SignInAsync(user, isPersistent: false);

        return model.SelectedRole == UserRole.Lecturer
            ? RedirectToAction("Index", "LecturerDashboard")
            : RedirectToAction("Index", "StudentDashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
