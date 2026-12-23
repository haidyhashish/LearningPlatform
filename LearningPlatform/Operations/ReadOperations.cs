using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlatform.Operations;

public static class ReadOperations
{
    public static void FindCourse(int id, string title)
    {
        using var context = new LearningDbContext();
        var byId = context.Courses.Find(id);
        Console.WriteLine(byId is null ? $"Course {id} not found" : $"By Id: {byId.Title}");

        var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
        Console.WriteLine(byTitle is null ? $"'{title}' not found" : $"By title: {byTitle.Title} (Id {byTitle.Id})");
    }

    public static void FilterCourses(decimal min, decimal max)
    {
        using var context = new LearningDbContext();
        if (min < 0 || min > max)
        {
            Console.WriteLine("Invalid price range.");
            return;
        }

        var courses = context.Courses
            .Where(c => c.Price >= min && c.Price <= max)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })
            .ToList();

        if (courses.Count == 0) Console.WriteLine("No courses in this range.");
        foreach (var c in courses)
            Console.WriteLine($"{c.Title} | {c.Level} | {c.Price:0.00}");
    }

    public static void ShowCategories(int parentId)
    {
        using var context = new LearningDbContext();
        if (context.Categories.Find(parentId) is null)
        {
            Console.WriteLine($"Category {parentId} not found.");
        }
        else
        {
            var subs = context.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
            Console.WriteLine($"Sub-categories of {parentId}: {string.Join(", ", subs.Select(c => c.Name))}");
        }

        var top = context.Categories.Where(c => c.ParentCategoryId == null).ToList();
        Console.WriteLine($"Top-level: {string.Join(", ", top.Select(c => c.Name))}");
    }

    public static void CourseRoster(int courseId)
    {
        using var context = new LearningDbContext();
        if (context.Courses.Find(courseId) is null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        var ids = context.Enrollments
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();
        var students = context.Students.Where(s => ids.Contains(s.Id)).ToList();

        Console.WriteLine($"Course {courseId} has {ids.Count} student(s):");
        foreach (var s in students)
            Console.WriteLine($"- {s.FullName}");
    }
}
