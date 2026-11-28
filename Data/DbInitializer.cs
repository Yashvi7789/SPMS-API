using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SPMSAPI.Models;
using TaskModel = SPMSAPI.Models.Task;

namespace SPMSAPI.Data
{
    public static class DbInitializer
    {
        public static async System.Threading.Tasks.Task InitializeAsync(IServiceProvider services)
        {
            // AppDbContext is registered as Scoped. Never resolve it directly from the application root provider.
            await using var scope = services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var migrations = db.Database.GetMigrations().ToList();
            if (migrations.Count > 0)
                await db.Database.MigrateAsync();
            else
                await db.Database.EnsureCreatedAsync();

            // Safety repair for databases created before FollowUpDate was added.
            // This is idempotent: on a fresh/up-to-date database it does nothing.
            await db.Database.ExecuteSqlRawAsync(
                """
                IF OBJECT_ID(N'[SPM_Task]', N'U') IS NOT NULL
                   AND COL_LENGTH(N'[SPM_Task]', N'FollowUpDate') IS NULL
                BEGIN
                    ALTER TABLE [SPM_Task] ADD [FollowUpDate] datetime2 NULL;
                END
                """
            );
            if (!await db.Roles.AnyAsync())
                db.Roles.AddRange(
                    new Role { RoleName = "Admin", Description = "System administrator" },
                    new Role { RoleName = "Faculty", Description = "Faculty supervisor" },
                    new Role { RoleName = "Student", Description = "Student user" }
                );
            if (!await db.Statuses.AnyAsync())
                db.Statuses.AddRange(
                    new Status { StatusName = "Pending", StatusCssClass = "pending" },
                    new Status { StatusName = "In Progress", StatusCssClass = "in-progress" },
                    new Status { StatusName = "Completed", StatusCssClass = "completed" },
                    new Status { StatusName = "Rejected", StatusCssClass = "rejected" }
                );
            if (!await db.Priorities.AnyAsync())
                db.Priorities.AddRange(
                    new Priority { PriorityName = "Low", PriorityCssClass = "low" },
                    new Priority { PriorityName = "Medium", PriorityCssClass = "medium" },
                    new Priority { PriorityName = "High", PriorityCssClass = "high" }
                );
            await db.SaveChangesAsync();
            if (!await db.Users.AnyAsync())
            {
                var hasher = new PasswordHasher<string>();
                db.Users.AddRange(
                    new User
                    {
                        FullName = "System Admin",
                        UserCode = "ADM001",
                        Email = "admin@spms.local",
                        PasswordHash = hasher.HashPassword("admin@spms.local", "Admin@123"),
                        MobileNumber = "9999999999",
                    },
                    new User
                    {
                        FullName = "Faculty One",
                        UserCode = "FAC001",
                        Email = "faculty1@spms.local",
                        PasswordHash = hasher.HashPassword("faculty1@spms.local", "Faculty@123"),
                        MobileNumber = "9999999998",
                    },
                    new User
                    {
                        FullName = "Faculty Two",
                        UserCode = "FAC002",
                        Email = "faculty2@spms.local",
                        PasswordHash = hasher.HashPassword("faculty2@spms.local", "Faculty@123"),
                        MobileNumber = "9999999997",
                    },
                    new User
                    {
                        FullName = "Student One",
                        UserCode = "STU001",
                        Email = "student1@spms.local",
                        PasswordHash = hasher.HashPassword("student1@spms.local", "Student@123"),
                        MobileNumber = "9999999996",
                    },
                    new User
                    {
                        FullName = "Student Two",
                        UserCode = "STU002",
                        Email = "student2@spms.local",
                        PasswordHash = hasher.HashPassword("student2@spms.local", "Student@123"),
                        MobileNumber = "9999999995",
                    },
                    new User
                    {
                        FullName = "Student Three",
                        UserCode = "STU003",
                        Email = "student3@spms.local",
                        PasswordHash = hasher.HashPassword("student3@spms.local", "Student@123"),
                        MobileNumber = "9999999994",
                    },
                    new User
                    {
                        FullName = "Student Four",
                        UserCode = "STU004",
                        Email = "student4@spms.local",
                        PasswordHash = hasher.HashPassword("student4@spms.local", "Student@123"),
                        MobileNumber = "9999999993",
                    }
                );
                await db.SaveChangesAsync();
                var roles = await db.Roles.ToDictionaryAsync(x => x.RoleName);
                var users = await db.Users.ToDictionaryAsync(x => x.Email);
                db.UserRoles.AddRange(
                    new UserRole
                    {
                        UserID = users["admin@spms.local"].UserID,
                        RoleID = roles["Admin"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["faculty1@spms.local"].UserID,
                        RoleID = roles["Faculty"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["faculty2@spms.local"].UserID,
                        RoleID = roles["Faculty"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["student1@spms.local"].UserID,
                        RoleID = roles["Student"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["student2@spms.local"].UserID,
                        RoleID = roles["Student"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["student3@spms.local"].UserID,
                        RoleID = roles["Student"].RoleID,
                    },
                    new UserRole
                    {
                        UserID = users["student4@spms.local"].UserID,
                        RoleID = roles["Student"].RoleID,
                    }
                );
                await db.SaveChangesAsync();
                var statuses = await db.Statuses.ToDictionaryAsync(x => x.StatusName);
                var f1 = users["faculty1@spms.local"];
                var s1 = users["student1@spms.local"];
                var project = new Project
                {
                    ProjectTitle = "Student Project Management System",
                    Description = "Sample SPMS project",
                    StudentID = s1.UserID,
                    FacultyID = f1.UserID,
                    ProjectStatus = statuses["In Progress"].StatusID,
                    StartDate = DateTime.UtcNow.Date,
                    EndDate = DateTime.UtcNow.Date.AddMonths(3),
                };
                db.Projects.Add(project);
                await db.SaveChangesAsync();
                var allocation = new ProjectAllocation
                {
                    ProjectID = project.ProjectID,
                    StudentID = s1.UserID,
                    FacultyID = f1.UserID,
                };
                db.ProjectAllocations.Add(allocation);
                await db.SaveChangesAsync();
                var priority = await db.Priorities.FirstAsync(x => x.PriorityName == "High");
                db.Tasks.AddRange(
                    new TaskModel
                    {
                        AllocationID = allocation.AllocationID,
                        TaskTitle = "Database Design",
                        TaskDescription = "Design normalized database",
                        TaskStatus = statuses["Completed"].StatusID,
                        PriorityID = priority.PriorityID,
                        AssignedScore = 20,
                        EarnedScore = 18,
                        ProgressPercentage = 100,
                        StartDate = DateTime.UtcNow.Date,
                        DueDate = DateTime.UtcNow.Date.AddDays(7),
                        CompletedDate = DateTime.UtcNow.Date.AddDays(6),
                    },
                    new TaskModel
                    {
                        AllocationID = allocation.AllocationID,
                        TaskTitle = "REST API CRUD",
                        TaskDescription = "Implement CRUD endpoints",
                        TaskStatus = statuses["In Progress"].StatusID,
                        PriorityID = priority.PriorityID,
                        AssignedScore = 30,
                        ProgressPercentage = 50,
                        StartDate = DateTime.UtcNow.Date.AddDays(7),
                        DueDate = DateTime.UtcNow.Date.AddDays(20),
                    }
                );
                await db.SaveChangesAsync();
                project.TotalTasks = 2;
                project.CompletedTasks = 1;
                project.ProgressPercentage = 50;
                await db.SaveChangesAsync();
            }
        }
    }
}
