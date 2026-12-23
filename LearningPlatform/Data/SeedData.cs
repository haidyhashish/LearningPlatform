using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.Data;

public partial class LearningDbContext
{
    partial void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instructor>().HasData(
            new Instructor { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@learn.com", Bio = "Backend developer", JoinDate = new DateTime(2025, 1, 10) },
            new Instructor { Id = 2, FullName = "Mona Samir", Email = "mona@learn.com", JoinDate = new DateTime(2025, 3, 5) });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Programming" },
            new Category { Id = 2, Name = "Backend", ParentCategoryId = 1 },
            new Category { Id = 3, Name = "ASP.NET", ParentCategoryId = 2 },
            new Category { Id = 4, Name = "Design" },
            new Category { Id = 5, Name = "Mobile", ParentCategoryId = 1 });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# Basics", Price = 300m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2025, 4, 1), InstructorId = 1, CategoryId = 2 },
            new Course { Id = 2, Title = "ASP.NET Core API", Price = 800m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2025, 5, 1), InstructorId = 1, CategoryId = 3 },
            new Course { Id = 3, Title = "UI Design", Price = 500m, Level = CourseLevel.Beginner, IsPublished = false, InstructorId = 2, CategoryId = 4 });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Sara Adel", Email = "sara@mail.com", DateOfBirth = new DateTime(2003, 2, 14) },
            new Student { Id = 2, FullName = "Omar Nabil", Email = "omar@mail.com", DateOfBirth = new DateTime(2002, 8, 30) });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2025, 6, 1), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.5m },
            new Enrollment { StudentId = 2, CourseId = 2, EnrollmentDate = new DateTime(2025, 6, 10), Progress = 40, Status = EnrollmentStatus.Active });
    }
}
