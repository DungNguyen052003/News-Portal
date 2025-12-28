using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Repositories
{
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Tag?> GetTagWithPostsAsync(int id)
        {
            return await _dbSet
                .Include(t => t.PostTags)
                .ThenInclude(pt => pt.Post)
                .FirstOrDefaultAsync(t => t.TagId == id);
        }

        public async Task<IEnumerable<Tag>> GetTagsWithPostCountAsync()
        {
            return await _dbSet
                .Include(t => t.PostTags)
                .ToListAsync();
        }

        public async Task<IEnumerable<Tag>> GetPopularTagsAsync(int count)
        {
            return await _dbSet
                .Include(t => t.PostTags)
                .OrderByDescending(t => t.PostTags.Count)
                .Take(count)
                .ToListAsync();
        }
    }
} 