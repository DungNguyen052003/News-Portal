using System.ComponentModel.DataAnnotations;

namespace FE_News_Project.Models
{
    public class PostFilterModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public string? AuthorId { get; set; }
        public bool? IsPublished { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class PostListViewModel
    {
        public List<PostViewModel> Posts { get; set; } = new List<PostViewModel>();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class PostViewModel
    {
        public int PostId { get; set; }
        public string Id { get; set; } // Để tương thích với code hiện tại
        public string AuthorId { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsPublished { get; set; }
        public List<TagViewModel> Tags { get; set; } = new List<TagViewModel>();
        public List<PostImageViewModel> Images { get; set; } = new List<PostImageViewModel>();
        public PostImageViewModel? DefaultImage { get; set; }
        public List<string>? ImageUrls { get; set; } // Để tương thích với code hiện tại
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
        public string? DefaultImageUrl { get; set; } // Thêm thuộc tính để hiển thị ảnh mặc định
    }

    public class PostCreateViewModel
    {
        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = null!;

        [Display(Name = "Xuất bản")]
        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "Phải có ít nhất một ảnh cho bài viết")]
        [Display(Name = "Hình ảnh")]
        public List<IFormFile> ImageFiles { get; set; } = new List<IFormFile>();

        [Required(ErrorMessage = "Phải chỉ định một ảnh mặc định")]
        [Display(Name = "Ảnh mặc định (số thứ tự)")]
        public int DefaultImageIndex { get; set; } = 0;

        [Display(Name = "Thẻ")]
        public List<int> TagIds { get; set; } = new List<int>();
        
        // Các thuộc tính bổ sung cho checkbox
        [Display(Name = "Danh sách thẻ")]
        public List<TagViewModel> AvailableTags { get; set; } = new List<TagViewModel>();
        
        [Display(Name = "Danh sách danh mục")]
        public List<CategoryViewModel> AvailableCategories { get; set; } = new List<CategoryViewModel>();
    }

    public class PostUpdateViewModel
    {
        public int PostId { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string Content { get; set; } = null!;

        public bool IsPublished { get; set; } = true;

        public List<PostImageViewModel> ExistingImages { get; set; } = new List<PostImageViewModel>();
        
        public List<IFormFile> NewImageFiles { get; set; } = new List<IFormFile>();
        
        public List<int> ImagesToDelete { get; set; } = new List<int>();

        [Required(ErrorMessage = "Phải chỉ định một ảnh mặc định")]
        public int DefaultImageId { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
        
        // Các thuộc tính bổ sung cho checkbox
        [Display(Name = "Danh sách thẻ")]
        public List<TagViewModel> AvailableTags { get; set; } = new List<TagViewModel>();
        
        [Display(Name = "Danh sách danh mục")]
        public List<CategoryViewModel> AvailableCategories { get; set; } = new List<CategoryViewModel>();
    }

    // Lớp EditPostViewModel để sử dụng trong trang Edit.cshtml
    public class EditPostViewModel
    {
        public int PostId { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; } = null!;

        [Display(Name = "Xuất bản")]
        public bool IsPublished { get; set; } = true;

        [Display(Name = "Ảnh hiện tại")]
        public List<PostImageViewModel> ExistingImages { get; set; } = new List<PostImageViewModel>();
        
        [Display(Name = "Thêm ảnh mới")]
        public List<IFormFile>? NewImages { get; set; } = new List<IFormFile>();
        
        [Display(Name = "Ảnh cần xóa")]
        public List<int> ImagesToDelete { get; set; } = new List<int>();

        [Display(Name = "Ảnh mặc định")]
        public int DefaultImageId { get; set; }

        [Display(Name = "Thẻ")]
        public List<int> TagIds { get; set; } = new List<int>();
        
        // Các thuộc tính bổ sung cho checkbox
        [Display(Name = "Danh sách thẻ")]
        public List<TagViewModel> AvailableTags { get; set; } = new List<TagViewModel>();
        
        [Display(Name = "Danh sách danh mục")]
        public List<CategoryViewModel> AvailableCategories { get; set; } = new List<CategoryViewModel>();

        // Phương thức chuyển đổi từ PostUpdateViewModel sang EditPostViewModel
        public static EditPostViewModel FromPostUpdateViewModel(PostUpdateViewModel model)
        {
            return new EditPostViewModel
            {
                PostId = model.PostId,
                CategoryId = model.CategoryId,
                Title = model.Title,
                Content = model.Content,
                IsPublished = model.IsPublished,
                ExistingImages = model.ExistingImages,
                DefaultImageId = model.DefaultImageId,
                TagIds = model.TagIds,
                AvailableCategories = model.AvailableCategories,
                AvailableTags = model.AvailableTags
            };
        }

        // Phương thức chuyển đổi từ EditPostViewModel sang PostUpdateViewModel
        public PostUpdateViewModel ToPostUpdateViewModel()
        {
            return new PostUpdateViewModel
            {
                PostId = this.PostId,
                CategoryId = this.CategoryId,
                Title = this.Title,
                Content = this.Content,
                IsPublished = this.IsPublished,
                ExistingImages = this.ExistingImages,
                NewImageFiles = this.NewImages,
                ImagesToDelete = this.ImagesToDelete,
                DefaultImageId = this.DefaultImageId,
                TagIds = this.TagIds
            };
        }
    }

    public class PostImageViewModel
    {
        public int PostImageId { get; set; }
        public int PostId { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryViewModel
    {
        public int CategoryId { get; set; }
        public string Id { get; set; } = string.Empty; // Để tương thích với code hiện tại
        public string Name { get; set; } = null!;
        public string? Description { get; set; } // Thêm thuộc tính Description
    }

    public class TagViewModel
    {
        public int TagId { get; set; }
        public string Id { get; set; } = string.Empty; // Để tương thích với code hiện tại
        public string Name { get; set; } = null!;
    }

    public class PostFilterViewModel
    {
        public int? CategoryId { get; set; }
        public string? CategoryIdString { get; set; }
        public int? TagId { get; set; }
        public List<string>? TagIds { get; set; }
        public string? AuthorId { get; set; }
        public bool? IsPublished { get; set; }
        public string? SearchTerm { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string OrderBy { get; set; } = "newest";
    }

    public class PaginatedResultViewModel<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        
        // Để tương thích với code hiện tại
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageCount { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < PageCount;
    }

    public class PagedResultDTO<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
    }
} 