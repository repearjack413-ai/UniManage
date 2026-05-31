# UniManage - University Course Management System

UniManage is an ASP.NET Core MVC university course management system for academic administration, student enrollment, assignment handling, grading, and messaging.

## Technologies Used

- ASP.NET Core MVC
- C# and Razor Views
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server LocalDB
- Bootstrap 5
- Bootstrap Icons

## Default Accounts

- Admin: `admin@unimanage.com` / `Admin@123`
- Lecturer: `lecturer@unimanage.com` / `Lecturer@123`
- Student: `student@unimanage.com` / `Student@123`

## Main Features

- Role-based login and dashboards
- Course management
- Course enrollment
- Assignment creation, submission, and grading
- Messaging between students and lecturers
- Seeded academic sample data
- Responsive Bootstrap UI

## Folder Structure

- `Controllers` - MVC controllers
- `Models` - EF entities and Identity user
- `ViewModels` - form and dashboard view models
- `Services` - business logic
- `Data` - DbContext
- `Views` - Razor views
- `wwwroot` - static assets

## Run the Project

1. Open the solution in Visual Studio 2019 or newer.
2. Restore packages if needed.
3. Ensure LocalDB is available.
4. Run the application.

## Database Notes

- The project is configured for LocalDB using the `DefaultConnection` connection string in `appsettings.json`.
- Get the nuget packages : 'Microsoft.Data.SqlClient" Version="7.0.1' and Microsoft.SqlServer.Server" Version="1.0.0

## Troubleshooting

- If the database does not exist, run the application once and let the startup seeding create it.
- If you cannot sign in, verify the seeded credentials.
- If LocalDB is unavailable, install the SQL Server Express LocalDB component.



