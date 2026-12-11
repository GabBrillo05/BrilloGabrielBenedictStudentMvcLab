using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Departments.Any() || context.Courses.Any() || context.Students.Any() || context.Enrollments.Any())
        {
            return;
        }

        var departments = new List<Department>
        {
            new() { Name = "Information Technology" },
            new() { Name = "Computer Science" },
            new() { Name = "Business Administration" }
        };
        context.Departments.AddRange(departments);
        context.SaveChanges();

        var courses = new List<Course>
        {
            new() { Title = "ADET", DepartmentId = departments[0].Id },
            new() { Title = "OOP", DepartmentId = departments[0].Id },
            new() { Title = "Web Development", DepartmentId = departments[0].Id },
            new() { Title = "Data Structures", DepartmentId = departments[1].Id },
            new() { Title = "Algorithms", DepartmentId = departments[1].Id },
            new() { Title = "Business Management", DepartmentId = departments[2].Id }
        };
        context.Courses.AddRange(courses);
        context.SaveChanges();

        var students = new List<Student>
        {
            new() { Name = "Juan Dela Cruz", Age = 20, Course = "BSIT" },
            new() { Name = "Maria Santos", Age = 21, Course = "BSIT" },
            new() { Name = "Pedro Reyes", Age = 19, Course = "BSCS" },
            new() { Name = "Ana Lopez", Age = 22, Course = "BSCS" },
            new() { Name = "Carlo Garcia", Age = 20, Course = "BSBA" }
        };
        context.Students.AddRange(students);
        context.SaveChanges();

        var enrollments = new List<Enrollment>
        {
            new() { StudentId = students[0].Id, CourseId = courses[0].Id },
            new() { StudentId = students[0].Id, CourseId = courses[1].Id },
            new() { StudentId = students[1].Id, CourseId = courses[0].Id },
            new() { StudentId = students[1].Id, CourseId = courses[2].Id },
            new() { StudentId = students[2].Id, CourseId = courses[3].Id },
            new() { StudentId = students[2].Id, CourseId = courses[4].Id },
            new() { StudentId = students[3].Id, CourseId = courses[1].Id },
            new() { StudentId = students[3].Id, CourseId = courses[3].Id },
            new() { StudentId = students[4].Id, CourseId = courses[5].Id },
            new() { StudentId = students[4].Id, CourseId = courses[2].Id }
        };
        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
    }
}
