using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface IPostLikeService
    {
        Task<PostLikesResponseDTO> GetLikesByPostIdAsync(int postId);
        Task<PostLikeResponseDTO> ToggleLikeAsync(PostLikeCreateDTO likeDto, string userId);
    }
} 