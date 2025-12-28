using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN232_News_Project.Models
{
    [Table("PostImage")]
    public class PostImage
    {
        [Key]
        public int PostImageId { get; set; }

        [Required]
        public int PostId { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; } = null!;

        [Required]
        public bool IsDefault { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        // Navigation property
        [ForeignKey("PostId")]
        public virtual Post Post { get; set; } = null!;
    }
} 