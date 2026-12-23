using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.Operations;

public static class UpdateOperations
{
    public static void ChangePrice(int courseId, decimal newPrice)
    {
        using var context = new LearningDbContext();
        var course = context.Courses.Find(courseId);
        if (course is null || newPrice < 0)
        {
            Console.WriteLine("Course not found or invalid price.");
            return;
        }

        course.Price = newPrice;
        context.SaveChanges();
        Console.WriteLine($"New price of '{course.Title}': {course.Price:0.00}");
    }

    public static void UpdateProgress(int studentId, int courseId, int progress)
    {
        using var context = new LearningDbContext();
        if (progress < 0 || progress > 100)
        {
            Console.WriteLine($"Rejected: progress {progress} must be between 0 and 100.");
            return;
        }

        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine("Enrollment not found.");
            return;
        }

        enrollment.Progress = progress;
        if (progress == 100)
        {
            enrollment.Status = EnrollmentStatus.Completed;
        }
        else if (enrollment.Status == EnrollmentStatus.Completed)
        {
            enrollment.Status = EnrollmentStatus.Active;
            enrollment.FinalGrade = null;
        }

        context.SaveChanges();
        Console.WriteLine($"Progress: {enrollment.Progress}%, status: {enrollment.Status}");
    }

    public static void PublishCourse(int courseId)
    {
        using var context = new LearningDbContext();
        var course = context.Courses.Find(courseId);
        if (course is null || course.IsPublished)
        {
            Console.WriteLine("Course not found or already published.");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Now;
        context.SaveChanges();
        Console.WriteLine($"'{course.Title}' published.");
    }
}
