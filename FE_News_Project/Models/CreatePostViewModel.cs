using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FE_News_Project.Models
{
    // Lớp này giờ kế thừa từ PostCreateViewModel để tương thích với API mới
    public class CreatePostViewModel : PostCreateViewModel
    {
        // Thêm các thuộc tính bổ sung nếu cần
        
        // Phương thức chuyển đổi từ PostCreateViewModel sang CreatePostViewModel
        public static CreatePostViewModel FromPostCreateViewModel(PostCreateViewModel model)
        {
            return new CreatePostViewModel
            {
                CategoryId = model.CategoryId,
                Title = model.Title,
                Content = model.Content,
                IsPublished = model.IsPublished,
                ImageFiles = model.ImageFiles,
                DefaultImageIndex = model.DefaultImageIndex,
                TagIds = model.TagIds,
                AvailableTags = model.AvailableTags,
                AvailableCategories = model.AvailableCategories
            };
        }
        
        // Phương thức chuyển đổi từ CreatePostViewModel sang PostCreateViewModel
        public PostCreateViewModel ToPostCreateViewModel()
        {
            return new PostCreateViewModel
            {
                CategoryId = this.CategoryId,
                Title = this.Title,
                Content = this.Content,
                IsPublished = this.IsPublished,
                ImageFiles = this.ImageFiles,
                DefaultImageIndex = this.DefaultImageIndex,
                TagIds = this.TagIds,
                AvailableTags = this.AvailableTags,
                AvailableCategories = this.AvailableCategories
            };
        }
    }
} 