using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPMSAPI.Models
{
    public class User
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? UserCode { get; set; }

        [Required, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string MobileNumber { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ProfilePicturePath { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; } = new HashSet<UserRole>();
        public virtual ICollection<Project> StudentProjects { get; set; } = new HashSet<Project>();
        public virtual ICollection<Project> FacultyProjects { get; set; } = new HashSet<Project>();
        public virtual ICollection<ProjectAllocation> StudentAllocations { get; set; } =
            new HashSet<ProjectAllocation>();
        public virtual ICollection<ProjectAllocation> FacultyAllocations { get; set; } =
            new HashSet<ProjectAllocation>();
    }
}
