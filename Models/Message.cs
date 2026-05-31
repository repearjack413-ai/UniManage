using System.ComponentModel.DataAnnotations;

namespace UniManage.Models;

public class Message
{
    [Key]
    public int MessageId { get; set; }

    [Required]
    public string SenderId { get; set; } = string.Empty;

    [Required]
    public string ReceiverId { get; set; } = string.Empty;

    public int? CourseId { get; set; }

    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Body { get; set; } = string.Empty;

    [Required]
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    [Required]
    public bool IsRead { get; set; }

    [Required]
    public bool IsDeletedBySender { get; set; }

    [Required]
    public bool IsDeletedByReceiver { get; set; }

    public ApplicationUser? Sender { get; set; }
    public ApplicationUser? Receiver { get; set; }
    public Course? Course { get; set; }
}
