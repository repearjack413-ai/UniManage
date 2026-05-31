using Microsoft.EntityFrameworkCore;
using UniManage.Data;
using UniManage.Models;
using UniManage.Models.Enums;

namespace UniManage.Services;

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApplicationDbContext _context;

    public DatabaseSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (await _context.Courses.AnyAsync())
        {
            return;
        }

        var lecturer1 = await _context.Users.SingleAsync(u => u.Email == "lecturer@unimanage.com");
        var lecturer2 = await _context.Users.SingleAsync(u => u.Email == "lecturer2@unimanage.com");
        var student1 = await _context.Users.SingleAsync(u => u.Email == "student@unimanage.com");
        var student2 = await _context.Users.SingleAsync(u => u.Email == "student2@unimanage.com");
        var student3 = await _context.Users.SingleAsync(u => u.Email == "student3@unimanage.com");
        var student4 = await _context.Users.SingleAsync(u => u.Email == "student4@unimanage.com");
        var student5 = await _context.Users.SingleAsync(u => u.Email == "student5@unimanage.com");

        var course1 = new Course
        {
            CourseCode = "CSC101",
            CourseTitle = "Introduction to Programming",
            Description = "Fundamentals of programming using C# and problem solving.",
            Credits = 3,
            Capacity = 30,
            Semester = "Fall",
            AcademicYear = "2025/2026",
            LecturerId = lecturer1.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var course2 = new Course
        {
            CourseCode = "CSC102",
            CourseTitle = "Object-Oriented Programming",
            Description = "Classes, inheritance, interfaces, and applied software design.",
            Credits = 3,
            Capacity = 28,
            Semester = "Spring",
            AcademicYear = "2025/2026",
            LecturerId = lecturer1.Id,
            PrerequisiteCourse = course1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var course3 = new Course
        {
            CourseCode = "IS201",
            CourseTitle = "Database Systems",
            Description = "Relational modelling, SQL, normalization, and transactions.",
            Credits = 4,
            Capacity = 35,
            Semester = "Fall",
            AcademicYear = "2025/2026",
            LecturerId = lecturer2.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var course4 = new Course
        {
            CourseCode = "SE202",
            CourseTitle = "Software Engineering",
            Description = "Requirements, testing, architecture, and project management.",
            Credits = 4,
            Capacity = 25,
            Semester = "Spring",
            AcademicYear = "2025/2026",
            LecturerId = lecturer2.Id,
            PrerequisiteCourse = course2,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var course5 = new Course
        {
            CourseCode = "CSC250",
            CourseTitle = "Web Application Development",
            Description = "Server-rendered and data-driven web applications using MVC.",
            Credits = 3,
            Capacity = 30,
            Semester = "Fall",
            AcademicYear = "2025/2026",
            LecturerId = lecturer1.Id,
            PrerequisiteCourse = course2,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Courses.AddRange(course1, course2, course3, course4, course5);
        await _context.SaveChangesAsync();

        var enrollments = new[]
        {
            new Enrollment { StudentId = student1.Id, CourseId = course1.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-40), Status = EnrollmentStatus.Completed, FinalGrade = 78m },
            new Enrollment { StudentId = student1.Id, CourseId = course2.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-20), Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = student2.Id, CourseId = course1.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-35), Status = EnrollmentStatus.Completed, FinalGrade = 84m },
            new Enrollment { StudentId = student2.Id, CourseId = course3.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-18), Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = student3.Id, CourseId = course3.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-22), Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = student4.Id, CourseId = course4.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-15), Status = EnrollmentStatus.Active },
            new Enrollment { StudentId = student5.Id, CourseId = course5.CourseId, EnrollmentDate = DateTime.UtcNow.AddDays(-10), Status = EnrollmentStatus.Active }
        };

        _context.Enrollments.AddRange(enrollments);

        var materials = new[]
        {
            new CourseMaterial
            {
                CourseId = course1.CourseId,
                LecturerId = lecturer1.Id,
                Title = "Programming Basics Slides",
                Description = "Week 1 lecture slides.",
                FilePathOrUrl = "/materials/csc101-week1.pdf",
                UploadedAt = DateTime.UtcNow.AddDays(-30)
            },
            new CourseMaterial
            {
                CourseId = course3.CourseId,
                LecturerId = lecturer2.Id,
                Title = "Database Normalization Guide",
                Description = "Revision notes for normalization.",
                FilePathOrUrl = "/materials/is201-normalization.pdf",
                UploadedAt = DateTime.UtcNow.AddDays(-20)
            }
        };

        _context.CourseMaterials.AddRange(materials);

        var assignment1 = new Assignment
        {
            CourseId = course2.CourseId,
            LecturerId = lecturer1.Id,
            Title = "OOP Design Exercise",
            Description = "Implement a class library demonstrating inheritance and interfaces.",
            Deadline = DateTime.UtcNow.AddDays(7),
            TotalMarks = 100,
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-5)
        };

        var assignment2 = new Assignment
        {
            CourseId = course3.CourseId,
            LecturerId = lecturer2.Id,
            Title = "SQL Query Set",
            Description = "Write SQL queries for joins, grouping, and subqueries.",
            Deadline = DateTime.UtcNow.AddDays(5),
            TotalMarks = 100,
            CreatedAt = DateTime.UtcNow.AddDays(-4),
            UpdatedAt = DateTime.UtcNow.AddDays(-4)
        };

        _context.Assignments.AddRange(assignment1, assignment2);
        await _context.SaveChangesAsync();

        var submissions = new[]
        {
            new AssignmentSubmission
            {
                AssignmentId = assignment1.AssignmentId,
                StudentId = student1.Id,
                SubmissionText = "Completed class library and sample tests.",
                FilePath = "/submissions/student1-oop.zip",
                SubmittedAt = DateTime.UtcNow.AddDays(-1),
                IsLate = false,
                MarksAwarded = 82m,
                Feedback = "Good design and clear implementation.",
                GradedAt = DateTime.UtcNow.AddHours(-12),
                Status = SubmissionStatus.Graded
            },
            new AssignmentSubmission
            {
                AssignmentId = assignment2.AssignmentId,
                StudentId = student2.Id,
                SubmissionText = "Submitted SQL scripts covering all required queries.",
                FilePath = "/submissions/student2-sql.sql",
                SubmittedAt = DateTime.UtcNow.AddHours(-5),
                IsLate = false,
                Status = SubmissionStatus.Submitted
            }
        };

        _context.AssignmentSubmissions.AddRange(submissions);

        var messages = new[]
        {
            new Message
            {
                SenderId = student1.Id,
                ReceiverId = lecturer1.Id,
                CourseId = course2.CourseId,
                Subject = "Question about OOP assignment",
                Body = "Could you clarify the expected class hierarchy?",
                SentAt = DateTime.UtcNow.AddHours(-20),
                IsRead = true,
                IsDeletedBySender = false,
                IsDeletedByReceiver = false
            },
            new Message
            {
                SenderId = lecturer1.Id,
                ReceiverId = student1.Id,
                CourseId = course2.CourseId,
                Subject = "Re: Question about OOP assignment",
                Body = "Use a base abstraction for shared behavior, then extend it with concrete types.",
                SentAt = DateTime.UtcNow.AddHours(-18),
                IsRead = false,
                IsDeletedBySender = false,
                IsDeletedByReceiver = false
            }
        };

        _context.Messages.AddRange(messages);

        var logs = new[]
        {
            new SystemLog
            {
                UserId = lecturer1.Id,
                Action = "CreateAssignment",
                Details = "Created OOP Design Exercise for CSC102.",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new SystemLog
            {
                UserId = student1.Id,
                Action = "SubmitAssignment",
                Details = "Submitted OOP Design Exercise.",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        _context.SystemLogs.AddRange(logs);

        await _context.SaveChangesAsync();
    }
}
