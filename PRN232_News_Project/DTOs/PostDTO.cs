using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class PostDTO
    {
        public int PostId { get; set; }
        public string AuthorId { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsPublished { get; set; }
        public List<TagDTO> Tags { get; set; } = new List<TagDTO>();
        public List<PostImageDTO>? Images { get; set; }
        public PostImageDTO? DefaultImage { get; set; }
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
    }

    public class PostCreateDTO
    {
        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string Content { get; set; } = null!;

        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "Phải có ít nhất một ảnh cho bài viết")]
        public List<PostImageCreateDTO> Images { get; set; } = new List<PostImageCreateDTO>();

        [Required(ErrorMessage = "Phải chỉ định một ảnh mặc định")]
        public int DefaultImageIndex { get; set; } = 0;

        public List<int> TagIds { get; set; } = new List<int>();
    }

    public class PostUpdateDTO
    {
        [Required(ErrorMessage = "ID bài viết không được để trống")]
        public int PostId { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string Content { get; set; } = null!;

        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "Phải có ít nhất một ảnh cho bài viết")]
        public List<PostImageUpdateDTO> Images { get; set; } = new List<PostImageUpdateDTO>();

        [Required(ErrorMessage = "Phải chỉ định một ảnh mặc định")]
        public int DefaultImageId { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
    }

    public class PostFilterDTO
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int? TagId { get; set; }
        public List<string>? TagIds { get; set; } = new List<string>();
        public string? AuthorId { get; set; }
        public bool? IsPublished { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "CreatedAt";
        public bool SortDesc { get; set; } = true;
    }

    public class PostImageDTO
    {
        public int PostImageId { get; set; }
        public int PostId { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PostImageCreateDTO
    {
        [Required(ErrorMessage = "URL ảnh không được để trống")]
        public string ImageUrl { get; set; } = null!;
    }

    public class PostImageUpdateDTO
    {
        public int? PostImageId { get; set; }
        
        [Required(ErrorMessage = "URL ảnh không được để trống")]
        public string ImageUrl { get; set; } = null!;
        
        public bool IsDelete { get; set; } = false;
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