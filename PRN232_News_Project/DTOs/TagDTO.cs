using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class TagDTO
    {
        public int TagId { get; set; }
        public string Name { get; set; } = null!;
    }

    public class TagCreateDTO
    {
        [Required(ErrorMessage = "Tên thẻ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên thẻ không được vượt quá 100 ký tự")]
        public string Name { get; set; } = null!;
    }

    public class TagUpdateDTO
    {
        [Required(ErrorMessage = "ID thẻ không được để trống")]
        public int TagId { get; set; }

        [Required(ErrorMessage = "Tên thẻ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên thẻ không được vượt quá 100 ký tự")]
        public string Name { get; set; } = null!;
    }
} 