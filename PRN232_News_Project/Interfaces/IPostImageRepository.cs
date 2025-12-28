using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface IPostImageRepository
    {
        Task<List<PostImage>> GetImagesByPostIdAsync(int postId);
        Task<PostImage?> GetByIdAsync(int id);
        Task<PostImage?> GetDefaultImageAsync(int postId);
        Task AddAsync(PostImage image);
        Task UpdateAsync(PostImage image);
        Task DeleteAsync(PostImage image);
        Task SetAllImagesAsNonDefaultAsync(int postId);
        Task<bool> SaveChangesAsync();
    }
} 