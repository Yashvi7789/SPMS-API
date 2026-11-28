using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPMSAPI.Models
{
    public class Project
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProjectID { get; set; }

        [Required, StringLength(200)]
        public string ProjectTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StudentID { get; set; }
        public int FacultyID { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        public int ProjectStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal ProgressPercentage { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual User Student { get; set; } = null!;
        public virtual User Faculty { get; set; } = null!;
        public virtual Status Status { get; set; } = null!;
        public virtual ICollection<ProjectAllocation> Allocations { get; set; } =
            new HashSet<ProjectAllocation>();
    }
}
