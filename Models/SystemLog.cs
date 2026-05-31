using System.ComponentModel.DataAnnotations;

namespace UniManage.Models;

public class SystemLog
{
    [Key]
    public int LogId { get; set; }

    public string? UserId { get; set; }

    [Required]
    [StringLength(200)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Details { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
}
