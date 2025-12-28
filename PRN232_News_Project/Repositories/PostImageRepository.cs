using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Repositories
{
    public class PostImageRepository : IPostImageRepository
    {
        private readonly ApplicationDbContext _context;

        public PostImageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PostImage>> GetImagesByPostIdAsync(int postId)
        {
            return await _context.PostImages
                .Where(i => i.PostId == postId)
                .OrderByDescending(i => i.IsDefault)
                .ThenBy(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<PostImage?> GetByIdAsync(int id)
        {
            return await _context.PostImages.FindAsync(id);
        }

        public async Task<PostImage?> GetDefaultImageAsync(int postId)
        {
            return await _context.PostImages
                .Where(i => i.PostId == postId && i.IsDefault)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(PostImage image)
        {
            await _context.PostImages.AddAsync(image);
        }

        public async Task UpdateAsync(PostImage image)
        {
            _context.Entry(image).State = EntityState.Modified;
        }

        public async Task DeleteAsync(PostImage image)
        {
            _context.PostImages.Remove(image);
        }

        public async Task SetAllImagesAsNonDefaultAsync(int postId)
        {
            var images = await _context.PostImages
                .Where(i => i.PostId == postId)
                .ToListAsync();

            foreach (var image in images)
            {
                image.IsDefault = false;
                _context.Entry(image).State = EntityState.Modified;
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
} 