using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface IPostService
    {
        Task<PagedResultDTO<PostDTO>> GetAllPostsAsync(PostFilterDTO filter);
        Task<PostDTO?> GetPostByIdAsync(int id);
        Task<IEnumerable<PostDTO>> GetPostsByAuthorIdAsync(string authorId);
        Task<IEnumerable<PostDTO>> GetPostsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<PostDTO>> GetPostsByTagIdAsync(int tagId);
        Task<PostDTO> CreatePostAsync(PostCreateDTO postDto, string authorId);
        Task<PostDTO?> UpdatePostAsync(PostUpdateDTO postDto, string userId);
        Task<bool> DeletePostAsync(int id, string userId);
        Task<bool> TogglePostPublishStatusAsync(int id, string userId);
        Task<bool> IsPostAuthorAsync(int postId, string userId);
        Task<int> GetPostsCountAsync();
        Task<int> GetPostsCountByAuthorAsync(string authorId);
        Task<int> GetPostsCountByCategoryAsync(int categoryId);
        Task<List<PostDTO>> GetAllPostsForODataAsync();
        IQueryable<PostDTO> GetAllPostsQueryable();
        
        // Phương thức mới để quản lý ảnh
        Task<List<PostImageDTO>> GetPostImagesAsync(int postId);
        Task<PostImageDTO?> GetDefaultImageAsync(int postId);
        Task<PostImageDTO> AddPostImageAsync(int postId, PostImageCreateDTO imageDto);
        Task<bool> UpdatePostImageAsync(int postId, PostImageUpdateDTO imageDto, string userId);
        Task<bool> DeletePostImageAsync(int imageId, string userId);
        Task<bool> SetDefaultImageAsync(int postId, int imageId, string userId);
    }
} 