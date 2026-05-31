namespace UniManage.ViewModels;

public class SystemLogListItemViewModel
{
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
