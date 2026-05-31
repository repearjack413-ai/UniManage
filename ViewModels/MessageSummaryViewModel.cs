namespace UniManage.ViewModels;

public class MessageSummaryViewModel
{
    public int MessageId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string SenderOrReceiver { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsRead { get; set; }
}
