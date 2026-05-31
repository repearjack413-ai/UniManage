using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using UniManage.Data;

#nullable disable

namespace UniManage.Migrations;

[DbContext(typeof(ApplicationDbContext))]
partial class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "9.0.13");

        modelBuilder.Entity("UniManage.Models.ApplicationUser", b =>
        {
            b.Property<string>("Id").HasColumnType("nvarchar(450)");
            b.Property<int>("AccessFailedCount").HasColumnType("int");
            b.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Department").HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("Email").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<bool>("EmailConfirmed").HasColumnType("bit");
            b.Property<string>("FullName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<string>("LecturerNumber").HasMaxLength(30).HasColumnType("nvarchar(30)");
            b.Property<bool>("LockoutEnabled").HasColumnType("bit");
            b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetimeoffset");
            b.Property<string>("NormalizedEmail").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("NormalizedUserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("PasswordHash").HasColumnType("nvarchar(max)");
            b.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)");
            b.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit");
            b.Property<string>("Role").HasMaxLength(50).HasColumnType("nvarchar(50)");
            b.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)");
            b.Property<bool>("TwoFactorEnabled").HasColumnType("bit");
            b.Property<string>("StudentNumber").HasMaxLength(30).HasColumnType("nvarchar(30)");
            b.Property<string>("UserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.HasKey("Id");
            b.ToTable("AspNetUsers");
        });

        modelBuilder.Entity("UniManage.Models.Course", b =>
        {
            b.Property<int>("CourseId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("AcademicYear").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
            b.Property<int>("Capacity").HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("CourseCode").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
            b.Property<string>("CourseTitle").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<string>("Description").IsRequired().HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            b.Property<string>("LecturerId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<string>("Semester").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
            b.Property<int?>("PrerequisiteCourseId").HasColumnType("int");
            b.Property<DateTime>("UpdatedAt").HasColumnType("datetime2");
            b.Property<int>("Credits").HasColumnType("int");
            b.HasKey("CourseId");
            b.HasIndex("CourseCode").IsUnique();
            b.HasIndex("LecturerId");
            b.HasIndex("PrerequisiteCourseId");
            b.ToTable("Courses");
        });

        modelBuilder.Entity("UniManage.Models.Enrollment", b =>
        {
            b.Property<int>("EnrollmentId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("CourseId").HasColumnType("int");
            b.Property<DateTime>("EnrollmentDate").HasColumnType("datetime2");
            b.Property<decimal?>("FinalGrade").HasColumnType("decimal(18,2)");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<string>("StudentId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("EnrollmentId");
            b.HasIndex("StudentId", "CourseId").IsUnique();
            b.HasIndex("CourseId");
            b.ToTable("Enrollments");
        });

        modelBuilder.Entity("UniManage.Models.CourseMaterial", b =>
        {
            b.Property<int>("MaterialId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("CourseId").HasColumnType("int");
            b.Property<string>("Description").HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            b.Property<string>("FilePathOrUrl").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("LecturerId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<DateTime>("UploadedAt").HasColumnType("datetime2");
            b.Property<string>("Title").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.HasKey("MaterialId");
            b.HasIndex("CourseId");
            b.HasIndex("LecturerId");
            b.ToTable("CourseMaterials");
        });

        modelBuilder.Entity("UniManage.Models.Assignment", b =>
        {
            b.Property<int>("AssignmentId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<int>("CourseId").HasColumnType("int");
            b.Property<string>("Description").IsRequired().HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            b.Property<DateTime>("Deadline").HasColumnType("datetime2");
            b.Property<string>("LecturerId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<int>("TotalMarks").HasColumnType("int");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<DateTime>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("AssignmentId");
            b.HasIndex("CourseId");
            b.HasIndex("LecturerId");
            b.ToTable("Assignments");
        });

        modelBuilder.Entity("UniManage.Models.AssignmentSubmission", b =>
        {
            b.Property<int>("SubmissionId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("AssignmentId").HasColumnType("int");
            b.Property<string>("StudentId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<string>("SubmissionText").IsRequired().HasMaxLength(4000).HasColumnType("nvarchar(4000)");
            b.Property<string>("FilePath").HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<DateTime>("SubmittedAt").HasColumnType("datetime2");
            b.Property<bool>("IsLate").HasColumnType("bit");
            b.Property<decimal?>("MarksAwarded").HasColumnType("decimal(18,2)");
            b.Property<string>("Feedback").HasMaxLength(2000).HasColumnType("nvarchar(2000)");
            b.Property<DateTime?>("GradedAt").HasColumnType("datetime2");
            b.Property<int>("Status").HasColumnType("int");
            b.HasKey("SubmissionId");
            b.HasIndex("AssignmentId", "StudentId").IsUnique();
            b.HasIndex("StudentId");
            b.ToTable("AssignmentSubmissions");
        });

        modelBuilder.Entity("UniManage.Models.Message", b =>
        {
            b.Property<int>("MessageId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int?>("CourseId").HasColumnType("int");
            b.Property<string>("Body").IsRequired().HasMaxLength(4000).HasColumnType("nvarchar(4000)");
            b.Property<bool>("IsDeletedByReceiver").HasColumnType("bit");
            b.Property<bool>("IsDeletedBySender").HasColumnType("bit");
            b.Property<bool>("IsRead").HasColumnType("bit");
            b.Property<string>("ReceiverId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<DateTime>("SentAt").HasColumnType("datetime2");
            b.Property<string>("SenderId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<string>("Subject").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.HasKey("MessageId");
            b.HasIndex("CourseId");
            b.HasIndex("ReceiverId");
            b.HasIndex("SenderId");
            b.ToTable("Messages");
        });

        modelBuilder.Entity("UniManage.Models.SystemLog", b =>
        {
            b.Property<int>("LogId").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("Action").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Details").IsRequired().HasMaxLength(4000).HasColumnType("nvarchar(4000)");
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.HasKey("LogId");
            b.HasIndex("UserId");
            b.ToTable("SystemLogs");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole", b =>
        {
            b.Property<string>("Id").HasColumnType("nvarchar(450)");
            b.Property<string>("ConcurrencyStamp").HasColumnType("nvarchar(max)");
            b.Property<string>("Name").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("NormalizedName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.HasKey("Id");
            b.HasIndex("NormalizedName").IsUnique().HasFilter("[NormalizedName] IS NOT NULL");
            b.ToTable("AspNetRoles");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            b.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            b.Property<string>("RoleId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("RoleId");
            b.ToTable("AspNetRoleClaims");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            b.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            b.Property<string>("UserId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("AspNetUserClaims");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
        {
            b.Property<string>("LoginProvider").HasColumnType("nvarchar(450)");
            b.Property<string>("ProviderKey").HasColumnType("nvarchar(450)");
            b.Property<string>("ProviderDisplayName").HasColumnType("nvarchar(max)");
            b.Property<string>("UserId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("LoginProvider", "ProviderKey");
            b.HasIndex("UserId");
            b.ToTable("AspNetUserLogins");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
        {
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.Property<string>("RoleId").HasColumnType("nvarchar(450)");
            b.HasKey("UserId", "RoleId");
            b.HasIndex("RoleId");
            b.ToTable("AspNetUserRoles");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
        {
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.Property<string>("LoginProvider").HasColumnType("nvarchar(450)");
            b.Property<string>("Name").HasColumnType("nvarchar(450)");
            b.Property<string>("Value").HasColumnType("nvarchar(max)");
            b.HasKey("UserId", "LoginProvider", "Name");
            b.ToTable("AspNetUserTokens");
        });

        modelBuilder.Entity("UniManage.Models.Course", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", "Lecturer")
                .WithMany("CoursesTaught")
                .HasForeignKey("LecturerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("UniManage.Models.Course", "PrerequisiteCourse")
                .WithMany("PrerequisiteForCourses")
                .HasForeignKey("PrerequisiteCourseId")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity("UniManage.Models.Enrollment", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", "Student")
                .WithMany("Enrollments")
                .HasForeignKey("StudentId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("UniManage.Models.Course", "Course")
                .WithMany("Enrollments")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.CourseMaterial", b =>
        {
            b.HasOne("UniManage.Models.Course", "Course")
                .WithMany("Materials")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("UniManage.Models.ApplicationUser", "Lecturer")
                .WithMany("UploadedMaterials")
                .HasForeignKey("LecturerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.Assignment", b =>
        {
            b.HasOne("UniManage.Models.Course", "Course")
                .WithMany("Assignments")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("UniManage.Models.ApplicationUser", "Lecturer")
                .WithMany("CreatedAssignments")
                .HasForeignKey("LecturerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.AssignmentSubmission", b =>
        {
            b.HasOne("UniManage.Models.Assignment", "Assignment")
                .WithMany("Submissions")
                .HasForeignKey("AssignmentId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("UniManage.Models.ApplicationUser", "Student")
                .WithMany("Submissions")
                .HasForeignKey("StudentId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.Message", b =>
        {
            b.HasOne("UniManage.Models.Course", "Course")
                .WithMany("Messages")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.SetNull);

            b.HasOne("UniManage.Models.ApplicationUser", "Receiver")
                .WithMany("ReceivedMessages")
                .HasForeignKey("ReceiverId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("UniManage.Models.ApplicationUser", "Sender")
                .WithMany("SentMessages")
                .HasForeignKey("SenderId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.SystemLog", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", "User")
                .WithMany("SystemLogs")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
        {
            b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                .WithMany()
                .HasForeignKey("RoleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
        {
            b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                .WithMany()
                .HasForeignKey("RoleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("UniManage.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
        {
            b.HasOne("UniManage.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("UniManage.Models.ApplicationUser", b =>
        {
            b.Navigation("CoursesTaught");
            b.Navigation("CreatedAssignments");
            b.Navigation("Enrollments");
            b.Navigation("ReceivedMessages");
            b.Navigation("SentMessages");
            b.Navigation("Submissions");
            b.Navigation("SystemLogs");
            b.Navigation("UploadedMaterials");
        });

        modelBuilder.Entity("UniManage.Models.Assignment", b =>
        {
            b.Navigation("Course");
            b.Navigation("Lecturer");
            b.Navigation("Submissions");
        });

        modelBuilder.Entity("UniManage.Models.AssignmentSubmission", b =>
        {
            b.Navigation("Assignment");
            b.Navigation("Student");
        });

        modelBuilder.Entity("UniManage.Models.Course", b =>
        {
            b.Navigation("Assignments");
            b.Navigation("Enrollments");
            b.Navigation("Lecturer");
            b.Navigation("Materials");
            b.Navigation("Messages");
            b.Navigation("PrerequisiteCourse");
            b.Navigation("PrerequisiteForCourses");
        });

        modelBuilder.Entity("UniManage.Models.CourseMaterial", b =>
        {
            b.Navigation("Course");
            b.Navigation("Lecturer");
        });

        modelBuilder.Entity("UniManage.Models.Enrollment", b =>
        {
            b.Navigation("Course");
            b.Navigation("Student");
        });

        modelBuilder.Entity("UniManage.Models.Message", b =>
        {
            b.Navigation("Course");
            b.Navigation("Receiver");
            b.Navigation("Sender");
        });

        modelBuilder.Entity("UniManage.Models.SystemLog", b =>
        {
            b.Navigation("User");
        });
    }
}
