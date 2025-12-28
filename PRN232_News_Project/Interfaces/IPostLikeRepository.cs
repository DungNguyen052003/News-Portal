using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface IPostLikeRepository
    {
        Task<IEnumerable<PostLike>> GetLikesByPostIdAsync(int postId);
        Task<int> GetLikesCountByPostIdAsync(int postId);
        Task<PostLike?> GetLikeByPostAndUserAsync(int postId, string userId);
        Task<PostLike> CreateLikeAsync(PostLike like);
        Task<bool> DeleteLikeAsync(int likeId);
        Task<bool> DeleteLikeByPostAndUserAsync(int postId, string userId);
        Task<bool> DeleteLikesByPostIdAsync(int postId);
        Task<bool> HasUserLikedPostAsync(int postId, string userId);
    }
} 