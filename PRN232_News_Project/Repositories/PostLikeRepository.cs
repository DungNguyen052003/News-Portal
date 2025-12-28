using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Repositories
{
    public class PostLikeRepository : IPostLikeRepository
    {
        private readonly ApplicationDbContext _context;

        public PostLikeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PostLike>> GetLikesByPostIdAsync(int postId)
        {
            return await _context.PostLikes
                .Include(l => l.User)
                .Where(l => l.PostId == postId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetLikesCountByPostIdAsync(int postId)
        {
            return await _context.PostLikes
                .Where(l => l.PostId == postId)
                .CountAsync();
        }

        public async Task<PostLike?> GetLikeByPostAndUserAsync(int postId, string userId)
        {
            return await _context.PostLikes
                .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);
        }

        public async Task<PostLike> CreateLikeAsync(PostLike like)
        {
            _context.PostLikes.Add(like);
            await _context.SaveChangesAsync();
            return like;
        }

        public async Task<bool> DeleteLikeAsync(int likeId)
        {
            var like = await _context.PostLikes.FindAsync(likeId);
            if (like != null)
            {
                _context.PostLikes.Remove(like);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteLikeByPostAndUserAsync(int postId, string userId)
        {
            var like = await _context.PostLikes
                .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId);
            
            if (like != null)
            {
                _context.PostLikes.Remove(like);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteLikesByPostIdAsync(int postId)
        {
            var likes = await _context.PostLikes.Where(l => l.PostId == postId).ToListAsync();
            if (likes.Any())
            {
                _context.PostLikes.RemoveRange(likes);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> HasUserLikedPostAsync(int postId, string userId)
        {
            return await _context.PostLikes
                .AnyAsync(l => l.PostId == postId && l.UserId == userId);
        }
    }
} 