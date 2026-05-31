using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniManage.ViewModels;

public class MessageFormViewModel
{
    public int? MessageId { get; set; }

    [Required]
    public string ReceiverId { get; set; } = string.Empty;

    [StringLength(200)]
    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Body { get; set; } = string.Empty;

    public int? CourseId { get; set; }

    public IEnumerable<SelectListItem> Receivers { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Courses { get; set; } = Array.Empty<SelectListItem>();
}
