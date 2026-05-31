using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;
using UniManage.ViewModels;

namespace UniManage.Services;

public class MessageService : IMessageService
{
    private readonly ApplicationDbContext _context;

    public MessageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> SendMessageAsync(string senderId, MessageFormViewModel model)
    {
        if (!await _context.Users.AnyAsync(u => u.Id == model.ReceiverId))
        {
            return (false, "Receiver not found.");
        }

        if (model.CourseId.HasValue)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == model.CourseId.Value);
            if (course is null)
            {
                return (false, "Course not found.");
            }
        }

        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = model.ReceiverId,
            CourseId = model.CourseId,
            Subject = model.Subject.Trim(),
            Body = model.Body.Trim(),
            SentAt = DateTime.UtcNow,
            IsRead = false,
            IsDeletedBySender = false,
            IsDeletedByReceiver = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return (true, "Message sent successfully.");
    }

    public async Task<(bool Success, string Message)> ReplyAsync(string senderId, int messageId, string body)
    {
        var original = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == messageId);
        if (original is null)
        {
            return (false, "Message not found.");
        }

        var reply = new Message
        {
            SenderId = senderId,
            ReceiverId = original.SenderId,
            CourseId = original.CourseId,
            Subject = original.Subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
                ? original.Subject
                : $"Re: {original.Subject}",
            Body = body.Trim(),
            SentAt = DateTime.UtcNow,
            IsRead = false,
            IsDeletedBySender = false,
            IsDeletedByReceiver = false
        };

        _context.Messages.Add(reply);
        await _context.SaveChangesAsync();
        return (true, "Reply sent successfully.");
    }
}
