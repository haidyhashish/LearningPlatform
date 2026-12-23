using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.Operations;

public static class CreateOperations
{
    public static int AddInstructor(string name, string email)
    {
        using var context = new LearningDbContext();
        var existing = context.Instructors.FirstOrDefault(i => i.Email == email);
        if (existing is not null)
        {
            Console.WriteLine($"Instructor already exists with Id {existing.Id}");
            return existing.Id;
        }

        var instructor = new Instructor { FullName = name, Email = email, JoinDate = DateTime.Today };
        context.Instructors.Add(instructor);
        context.SaveChanges();
        Console.WriteLine($"Instructor added with Id {instructor.Id}");
        return instructor.Id;
    }

    public static int AddCourse(string title, decimal price, int instructorId, int categoryId)
    {
        using var context = new LearningDbContext();
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200 || price < 0)
        {
            Console.WriteLine("Invalid title or price.");
            return 0;
        }
        if (!context.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"Instructor {instructorId} not found.");
            return 0;
        }
        if (!context.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return 0;
        }

        var course = new Course
        {
            Title = title,
            Price = price,
            Level = CourseLevel.Beginner,
            InstructorId = instructorId,
            CategoryId = categoryId
        };
        context.Courses.Add(course);
        context.SaveChanges();
        Console.WriteLine($"Course added with Id {course.Id}");
        return course.Id;
    }

    public static List<int> AddStudents()
    {
        using var context = new LearningDbContext();
        var students = new List<Student>
        {
            new() { FullName = "Nour Hassan", Email = "nour@mail.com", DateOfBirth = new DateTime(2004, 1, 5) },
            new() { FullName = "Youssef Tarek", Email = "youssef@mail.com", DateOfBirth = new DateTime(2003, 7, 19) },
            new() { FullName = "Laila Mostafa", Email = "laila@mail.com", DateOfBirth = new DateTime(2002, 11, 2) }
        };

        var emails = students.Select(s => s.Email).ToList();
        var existing = context.Students.Where(s => emails.Contains(s.Email)).ToList();
        if (existing.Count > 0)
        {
            Console.WriteLine("Some of these students already exist, nothing was added.");
            return existing.Select(s => s.Id).ToList();
        }

        context.Students.AddRange(students);
        context.SaveChanges();
        Console.WriteLine($"Students added with Ids: {string.Join(", ", students.Select(s => s.Id))}");
        return students.Select(s => s.Id).ToList();
    }

    public static void Enroll(int studentId, int courseId)
    {
        using var context = new LearningDbContext();
        var course = context.Courses.Find(courseId);

        string? reason = null;
        if (context.Students.Find(studentId) is null) reason = "student not found";
        else if (course is null) reason = "course not found";
        else if (!course.IsPublished) reason = "course is not published";
        else if (context.Enrollments.Find(studentId, courseId) is not null) reason = "already enrolled";

        if (reason is not null)
        {
            Console.WriteLine($"Enrollment refused: {reason}.");
            return;
        }

        context.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.Now,
            Status = EnrollmentStatus.Active
        });
        context.SaveChanges();
        Console.WriteLine($"Student {studentId} enrolled in course {courseId}.");
    }
}
