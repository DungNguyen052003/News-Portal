using System.ComponentModel.DataAnnotations;

namespace FE_News_Project.Models
{
    public class CategoryDetailViewModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }

    public class CategoryCreateViewModel
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        public string Name { get; set; }
    }

    public class CategoryUpdateViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
        public string Name { get; set; }
    }

    public class CategoryListViewModel
    {
        public List<CategoryDetailViewModel> Categories { get; set; } = new List<CategoryDetailViewModel>();
    }
} 