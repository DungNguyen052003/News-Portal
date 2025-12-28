using System.ComponentModel.DataAnnotations;

namespace FE_News_Project.Models
{
    public class TagDetailViewModel
    {
        public int TagId { get; set; }
        public string Name { get; set; }
    }

    public class TagCreateViewModel
    {
        [Required(ErrorMessage = "Tên thẻ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên thẻ không được vượt quá 100 ký tự")]
        public string Name { get; set; }
    }

    public class TagUpdateViewModel
    {
        public int TagId { get; set; }

        [Required(ErrorMessage = "Tên thẻ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên thẻ không được vượt quá 100 ký tự")]
        public string Name { get; set; }
    }

    public class TagListViewModel
    {
        public List<TagDetailViewModel> Tags { get; set; } = new List<TagDetailViewModel>();
    }
} 