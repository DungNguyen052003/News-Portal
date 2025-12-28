using PRN232_News_Project.DTOs;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface IPostRepository : IGenericRepository<Post>
    {
        Task<Post?> GetPostWithDetailsAsync(int id);
        Task<IEnumerable<Post>> GetPostsByAuthorIdAsync(string authorId);
        Task<IEnumerable<Post>> GetPostsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Post>> GetPostsByTagIdAsync(int tagId);
        Task<(IEnumerable<Post> Posts, int TotalCount)> GetFilteredPostsAsync(PostFilterDTO filter);
        Task AddPostTagsAsync(int postId, List<int> tagIds);
        Task UpdatePostTagsAsync(int postId, List<int> tagIds);
        Task<bool> IsPostAuthorAsync(int postId, string userId);
        Task<int> GetPostsCountAsync();
        Task<int> GetPostsCountByAuthorAsync(string authorId);
        Task<int> GetPostsCountByCategoryAsync(int categoryId);
        
        // Phương thức mới để làm việc với ảnh
        Task<List<PostImage>> GetPostImagesAsync(int postId);
        Task<PostImage?> GetPostImageByIdAsync(int imageId);
        Task<PostImage?> GetDefaultImageAsync(int postId);
        Task AddPostImageAsync(PostImage image);
        Task UpdatePostImageAsync(PostImage image);
        Task DeletePostImageAsync(PostImage image);
        Task SetDefaultImageAsync(int postId, int imageId);
        Task<List<Post>> GetAllPostsWithDetailsAsync();
        IQueryable<Post> GetAllPostsQueryable();
    }
} 