using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace UniManage.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Role { get; set; }

    [StringLength(30)]
    public string? StudentNumber { get; set; }

    [StringLength(30)]
    public string? LecturerNumber { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Course> CoursesTaught { get; set; } = new List<Course>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<CourseMaterial> UploadedMaterials { get; set; } = new List<CourseMaterial>();
    public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
    public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
    public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    public ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();
}
