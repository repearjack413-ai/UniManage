using UniManage.ViewModels;

namespace UniManage.Services;

public interface IMessageService
{
    Task<(bool Success, string Message)> SendMessageAsync(string senderId, MessageFormViewModel model);
    Task<(bool Success, string Message)> ReplyAsync(string senderId, int messageId, string body);
}
