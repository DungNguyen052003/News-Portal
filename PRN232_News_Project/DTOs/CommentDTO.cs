using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class CommentDTO
    {
        public int CommentId { get; set; }
        public int PostId { get; set; }
        public string AuthorId { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string? AuthorPicture { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public List<CommentDTO>? Replies { get; set; }
    }

    public class CommentCreateDTO
    {
        [Required]
        public int PostId { get; set; }

        public int? ParentCommentId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Nội dung bình luận không được để trống")]
        public string Content { get; set; } = null!;
    }

    public class CommentUpdateDTO
    {
        [Required]
        [MinLength(1, ErrorMessage = "Nội dung bình luận không được để trống")]
        public string Content { get; set; } = null!;
    }

    public class CommentResponseDTO : ApiResponseDTO
    {
        public CommentDTO? Comment { get; set; }
    }

    public class CommentsResponseDTO : ApiResponseDTO
    {
        public List<CommentDTO>? Comments { get; set; }
    }
} 