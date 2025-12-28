using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetCategoryWithPostsAsync(int id);
        Task<IEnumerable<Category>> GetCategoriesWithPostCountAsync();
    }
} 