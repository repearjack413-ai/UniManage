using Microsoft.AspNetCore.Identity;
using UniManage.Models;
using UniManage.Models.Enums;

namespace UniManage.Services;

public class IdentitySeeder : IIdentitySeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentitySeeder(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task SeedAsync()
    {
        string[] roles = [UserRole.Admin, UserRole.Lecturer, UserRole.Student];

        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(
            "admin@unimanage.com",
            "Admin@123",
            "System Administrator",
            UserRole.Admin,
            department: "Information Technology");

        await EnsureUserAsync(
            "lecturer@unimanage.com",
            "Lecturer@123",
            "Dr. Samuel Carter",
            UserRole.Lecturer,
            lecturerNumber: "LEC-001",
            department: "Computer Science");

        await EnsureUserAsync(
            "lecturer2@unimanage.com",
            "Lecturer2@123",
            "Dr. Priya Nair",
            UserRole.Lecturer,
            lecturerNumber: "LEC-002",
            department: "Information Systems");

        await EnsureUserAsync(
            "student@unimanage.com",
            "Student@123",
            "Amina Khan",
            UserRole.Student,
            studentNumber: "STU-001",
            department: "Computer Science");

        await EnsureUserAsync(
            "student2@unimanage.com",
            "Student2@123",
            "David Okafor",
            UserRole.Student,
            studentNumber: "STU-002",
            department: "Computer Science");

        await EnsureUserAsync(
            "student3@unimanage.com",
            "Student3@123",
            "Sara Ahmed",
            UserRole.Student,
            studentNumber: "STU-003",
            department: "Information Systems");

        await EnsureUserAsync(
            "student4@unimanage.com",
            "Student4@123",
            "Noah Williams",
            UserRole.Student,
            studentNumber: "STU-004",
            department: "Software Engineering");

        await EnsureUserAsync(
            "student5@unimanage.com",
            "Student5@123",
            "Maya Patel",
            UserRole.Student,
            studentNumber: "STU-005",
            department: "Computer Science");
    }

    private async Task EnsureUserAsync(
        string email,
        string password,
        string fullName,
        string role,
        string? studentNumber = null,
        string? lecturerNumber = null,
        string? department = null)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            if (!await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }

            return;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            Role = role,
            StudentNumber = studentNumber,
            LecturerNumber = lecturerNumber,
            Department = department,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var error = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to seed user '{email}': {error}");
        }

        await _userManager.AddToRoleAsync(user, role);
    }
}
