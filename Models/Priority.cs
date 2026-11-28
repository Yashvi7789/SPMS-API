using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPMSAPI.Models
{
    public class Priority
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PriorityID { get; set; }

        [Required, StringLength(20)]
        public string PriorityName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string PriorityCssClass { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public virtual ICollection<Task> Tasks { get; set; } = new HashSet<Task>();
    }
}
