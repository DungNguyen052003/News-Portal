using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId)
        {
            // Lấy các comment gốc (không có parent comment)
            return await _context.Comments
                .Include(c => c.Author)
                .Where(c => c.PostId == postId && c.ParentCommentId == null)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment?> GetCommentByIdAsync(int commentId)
        {
            return await _context.Comments
                .Include(c => c.Author)
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.CommentId == commentId);
        }

        public async Task<IEnumerable<Comment>> GetRepliesByCommentIdAsync(int commentId)
        {
            return await _context.Comments
                .Include(c => c.Author)
                .Where(c => c.ParentCommentId == commentId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comment> CreateCommentAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment> UpdateCommentAsync(Comment comment)
        {
            _context.Entry(comment).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            // Xóa tất cả các reply trước
            var replies = await _context.Comments.Where(c => c.ParentCommentId == commentId).ToListAsync();
            if (replies.Any())
            {
                _context.Comments.RemoveRange(replies);
            }

            // Sau đó xóa comment chính
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteCommentsByPostIdAsync(int postId)
        {
            var comments = await _context.Comments.Where(c => c.PostId == postId).ToListAsync();
            if (comments.Any())
            {
                _context.Comments.RemoveRange(comments);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> CommentExistsAsync(int commentId)
        {
            return await _context.Comments.AnyAsync(c => c.CommentId == commentId);
        }

        public async Task<bool> IsAuthorOrPostAuthorAsync(int commentId, string userId)
        {
            var comment = await _context.Comments
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.CommentId == commentId);

            if (comment == null)
                return false;

            // Kiểm tra xem người dùng có phải là tác giả của comment hoặc tác giả của bài viết không
            return comment.AuthorId == userId || comment.Post.AuthorId == userId;
        }
    }
} 