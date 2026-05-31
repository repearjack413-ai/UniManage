using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Services;
using UniManage.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using UniManage.Models.Enums;

namespace UniManage.Controllers;

[Authorize]
public class MessagesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IMessageService _messageService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MessagesController(ApplicationDbContext context, IMessageService messageService, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _messageService = messageService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var messages = await _context.Messages
            .Where(m => (m.SenderId == user.Id && !m.IsDeletedBySender) || (m.ReceiverId == user.Id && !m.IsDeletedByReceiver))
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        return View(messages);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var message = await _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .FirstOrDefaultAsync(m => m.MessageId == id && ((m.SenderId == user.Id && !m.IsDeletedBySender) || (m.ReceiverId == user.Id && !m.IsDeletedByReceiver)));

        if (message is null)
        {
            return Forbid();
        }

        if (message.ReceiverId == user.Id && !message.IsRead)
        {
            message.IsRead = true;
            await _context.SaveChangesAsync();
        }

        return View(message);
    }

    public async Task<IActionResult> Compose(int? courseId = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = new MessageFormViewModel
        {
            CourseId = courseId,
            Receivers = await BuildReceiversAsync(user),
            Courses = await BuildCoursesAsync(user)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Compose(MessageFormViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            model.Receivers = await BuildReceiversAsync(user);
            model.Courses = await BuildCoursesAsync(user);
            return View(model);
        }

        var result = await _messageService.SendMessageAsync(user.Id, model);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string body)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            TempData["StatusMessage"] = "Reply body is required.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await _messageService.ReplyAsync(user.Id, id, body);
        TempData["StatusMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id);
        if (message is null)
        {
            return NotFound();
        }

        if (message.SenderId == user.Id)
        {
            message.IsDeletedBySender = true;
        }

        if (message.ReceiverId == user.Id)
        {
            message.IsDeletedByReceiver = true;
        }

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Message deleted from your view.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> BuildReceiversAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, UserRole.Student))
        {
            var lecturerIds = await _context.Enrollments
                .Where(e => e.StudentId == user.Id)
                .Select(e => e.Course!.LecturerId)
                .Distinct()
                .ToListAsync();

            return await _context.Users
                .Where(u => lecturerIds.Contains(u.Id))
                .Select(u => new SelectListItem(u.FullName, u.Id))
                .ToListAsync();
        }

        var studentIds = await _context.Assignments
            .Where(a => a.LecturerId == user.Id)
            .SelectMany(a => _context.Enrollments.Where(e => e.CourseId == a.CourseId).Select(e => e.StudentId))
            .Distinct()
            .ToListAsync();

        return await _context.Users
            .Where(u => studentIds.Contains(u.Id))
            .Select(u => new SelectListItem(u.FullName, u.Id))
            .ToListAsync();
    }

    private async Task<IEnumerable<SelectListItem>> BuildCoursesAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, UserRole.Student))
        {
            var courseIds = await _context.Enrollments
                .Where(e => e.StudentId == user.Id)
                .Select(e => e.CourseId)
                .ToListAsync();

            return await _context.Courses
                .Where(c => courseIds.Contains(c.CourseId))
                .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
                .ToListAsync();
        }

        var lecturerCourseIds = await _context.Courses
            .Where(c => c.LecturerId == user.Id)
            .Select(c => c.CourseId)
            .ToListAsync();

        return await _context.Courses
            .Where(c => lecturerCourseIds.Contains(c.CourseId))
            .Select(c => new SelectListItem(c.CourseCode + " - " + c.CourseTitle, c.CourseId.ToString()))
            .ToListAsync();
    }
}
