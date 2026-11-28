using Microsoft.EntityFrameworkCore;
using SPMSAPI.Models;

namespace SPMSAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Status> Statuses => Set<Status>();
        public DbSet<Priority> Priorities => Set<Priority>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<ProjectAllocation> ProjectAllocations => Set<ProjectAllocation>();
        public DbSet<Models.Task> Tasks => Set<Models.Task>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().ToTable("SPM_Role");
            modelBuilder.Entity<User>().ToTable("SPM_User");
            modelBuilder.Entity<UserRole>().ToTable("SPM_UserRole");
            modelBuilder.Entity<Status>().ToTable("SPM_Status");
            modelBuilder.Entity<Priority>().ToTable("SPM_Priority");
            modelBuilder.Entity<Project>().ToTable("SPM_Project");
            modelBuilder.Entity<ProjectAllocation>().ToTable("SPM_ProjectAllocation");
            modelBuilder.Entity<Models.Task>().ToTable("SPM_Task");

            modelBuilder
                .Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
            modelBuilder
                .Entity<Role>()
                .HasIndex(x => x.RoleName)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
            modelBuilder
                .Entity<Status>()
                .HasIndex(x => x.StatusName)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
            modelBuilder
                .Entity<Priority>()
                .HasIndex(x => x.PriorityName)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");
            modelBuilder.Entity<UserRole>().HasIndex(x => new { x.UserID, x.RoleID }).IsUnique();

            modelBuilder
                .Entity<UserRole>()
                .HasOne(x => x.User)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<UserRole>()
                .HasOne(x => x.Role)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.RoleID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<Project>()
                .HasOne(x => x.Student)
                .WithMany(x => x.StudentProjects)
                .HasForeignKey(x => x.StudentID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<Project>()
                .HasOne(x => x.Faculty)
                .WithMany(x => x.FacultyProjects)
                .HasForeignKey(x => x.FacultyID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<Project>()
                .HasOne(x => x.Status)
                .WithMany(x => x.Projects)
                .HasForeignKey(x => x.ProjectStatus)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<ProjectAllocation>()
                .HasOne(x => x.Project)
                .WithMany(x => x.Allocations)
                .HasForeignKey(x => x.ProjectID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<ProjectAllocation>()
                .HasOne(x => x.Student)
                .WithMany(x => x.StudentAllocations)
                .HasForeignKey(x => x.StudentID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<ProjectAllocation>()
                .HasOne(x => x.Faculty)
                .WithMany(x => x.FacultyAllocations)
                .HasForeignKey(x => x.FacultyID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder
                .Entity<Models.Task>()
                .HasOne(x => x.Allocation)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.AllocationID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<Models.Task>()
                .HasOne(x => x.Status)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.TaskStatus)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder
                .Entity<Models.Task>()
                .HasOne(x => x.Priority)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.PriorityID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>().Property(x => x.ProgressPercentage).HasPrecision(5, 2);
            modelBuilder.Entity<Models.Task>().Property(x => x.AssignedScore).HasPrecision(5, 2);
            modelBuilder.Entity<Models.Task>().Property(x => x.EarnedScore).HasPrecision(5, 2);
            modelBuilder
                .Entity<Models.Task>()
                .Property(x => x.ProgressPercentage)
                .HasPrecision(5, 2);
        }
    }
}
