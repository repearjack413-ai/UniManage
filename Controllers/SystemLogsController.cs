using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Controllers;

[Authorize(Roles = UserRole.Admin)]
public class SystemLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SystemLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _context.SystemLogs
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new SystemLogListItemViewModel
            {
                Action = l.Action,
                Details = l.Details,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return View(logs);
    }
}
