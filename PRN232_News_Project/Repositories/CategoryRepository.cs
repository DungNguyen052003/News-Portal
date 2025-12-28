using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Category?> GetCategoryWithPostsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Posts)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithPostCountAsync()
        {
            return await _dbSet
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Posts = c.Posts.ToList()
                })
                .ToListAsync();
        }
    }
} 