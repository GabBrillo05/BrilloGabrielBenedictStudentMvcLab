# StudentMvcLab

ASP.NET Core MVC + EF Core + SQLite lab project.

## Features
- CRUD for Departments, Courses, Students, and Enrollments
- Courses search by title and filter by department
- Student details page showing enrolled courses and departments
- Department delete guard (cannot delete a department that still has assigned courses)

## Run
1. Install the .NET 8 SDK.
2. From the `StudentMvcLab` folder, run:
   - `dotnet restore`
   - `dotnet ef database update` (or just `dotnet run`, which applies migrations and seeds data on startup)
   - `dotnet run`
3. Open the URL shown in the console (e.g. `https://localhost:7155`).

## Sample data
On first run the app seeds: 3 Departments, 6 Courses, 5 Students, and 10 Enrollments.
