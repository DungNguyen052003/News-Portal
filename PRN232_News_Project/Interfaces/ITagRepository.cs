using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface ITagRepository : IGenericRepository<Tag>
    {
        Task<Tag?> GetTagWithPostsAsync(int id);
        Task<IEnumerable<Tag>> GetTagsWithPostCountAsync();
        Task<IEnumerable<Tag>> GetPopularTagsAsync(int count);
    }
} 