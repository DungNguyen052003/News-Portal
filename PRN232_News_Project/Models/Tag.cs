using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN232_News_Project.Models
{
    [Table("Tag")]
    public class Tag
    {
        [Key]
        public int TagId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        // Navigation property
        public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
} 