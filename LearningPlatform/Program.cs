using LearningPlatform.Operations;

var instructorId = CreateOperations.AddInstructor("Hany Fathy", "hany@learn.com");
var courseId = CreateOperations.AddCourse("EF Core", 600m, instructorId, 3);
var studentIds = CreateOperations.AddStudents();
CreateOperations.Enroll(studentIds[0], 1);
CreateOperations.Enroll(studentIds[0], 1);
CreateOperations.Enroll(studentIds[0], courseId);

ReadOperations.FindCourse(1, "ASP.NET Core API");
ReadOperations.FilterCourses(200m, 700m);
ReadOperations.ShowCategories(1);
ReadOperations.CourseRoster(1);

UpdateOperations.ChangePrice(courseId, 650m);
UpdateOperations.UpdateProgress(studentIds[0], 1, 150);
UpdateOperations.UpdateProgress(studentIds[0], 1, 100);
UpdateOperations.PublishCourse(courseId);

DeleteOperations.Unenroll(studentIds[0], 1);
DeleteOperations.DeleteCategoryUnsafe(1);
DeleteOperations.DeleteCategorySafe(1);
DeleteOperations.DeleteCategorySafe(5);
foreach (var studentId in studentIds)
    CreateOperations.Enroll(studentId, courseId);
DeleteOperations.DeleteCourse(courseId);
