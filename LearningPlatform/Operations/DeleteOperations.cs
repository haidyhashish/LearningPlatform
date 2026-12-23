using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.Operations;

public static class DeleteOperations
{
    public static void Unenroll(int studentId, int courseId)
    {
        using var context = new LearningDbContext();
        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment is null)
        {
            Console.WriteLine("Enrollment not found.");
            return;
        }

        context.Enrollments.Remove(enrollment);
        context.SaveChanges();
        Console.WriteLine($"Student {studentId} unenrolled from course {courseId}.");
    }

    public static void DeleteCategoryUnsafe(int categoryId)
    {
        using var context = new LearningDbContext();
        var category = context.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        try
        {
            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine("Category deleted.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Delete failed: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    public static void DeleteCategorySafe(int categoryId)
    {
        using var context = new LearningDbContext();
        var category = context.Categories.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }
        if (context.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"'{category.Name}' has sub-categories and cannot be deleted.");
            return;
        }
        if (context.Courses.Any(c => c.CategoryId == categoryId))
        {
            Console.WriteLine($"'{category.Name}' has courses and cannot be deleted.");
            return;
        }

        context.Categories.Remove(category);
        context.SaveChanges();
        Console.WriteLine($"'{category.Name}' deleted.");
    }

    public static void DeleteCourse(int courseId)
    {
        using var context = new LearningDbContext();
        var course = context.Courses.Find(courseId);
        if (course is null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        Console.WriteLine($"Enrollments before: {context.Enrollments.Count(e => e.CourseId == courseId)}");
        context.Courses.Remove(course);
        context.SaveChanges();
        // The enrollments were removed because the Course-Enrollment relationship uses cascade delete.
        Console.WriteLine($"Enrollments after: {context.Enrollments.Count(e => e.CourseId == courseId)}");
    }
}
