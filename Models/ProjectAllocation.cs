using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPMSAPI.Models
{
    public class ProjectAllocation
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AllocationID { get; set; }
        public int ProjectID { get; set; }
        public int StudentID { get; set; }
        public int FacultyID { get; set; }
        public DateTime AllocatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual Project Project { get; set; } = null!;
        public virtual User Student { get; set; } = null!;
        public virtual User Faculty { get; set; } = null!;
        public virtual ICollection<Task> Tasks { get; set; } = new HashSet<Task>();
    }
}
