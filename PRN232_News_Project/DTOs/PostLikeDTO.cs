using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class PostLikeDTO
    {
        public int LikeId { get; set; }
        public int PostId { get; set; }
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }

    public class PostLikeCreateDTO
    {
        [Required]
        public int PostId { get; set; }
    }

    public class PostLikeResponseDTO : ApiResponseDTO
    {
        public int TotalLikes { get; set; }
        public bool IsLiked { get; set; }
    }

    public class PostLikesResponseDTO : ApiResponseDTO
    {
        public List<PostLikeDTO>? Likes { get; set; }
        public int TotalLikes { get; set; }
    }
} 