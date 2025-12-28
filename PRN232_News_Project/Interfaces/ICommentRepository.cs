using PRN232_News_Project.Models;

namespace PRN232_News_Project.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(int postId);
        Task<Comment?> GetCommentByIdAsync(int commentId);
        Task<IEnumerable<Comment>> GetRepliesByCommentIdAsync(int commentId);
        Task<Comment> CreateCommentAsync(Comment comment);
        Task<Comment> UpdateCommentAsync(Comment comment);
        Task<bool> DeleteCommentAsync(int commentId);
        Task<bool> DeleteCommentsByPostIdAsync(int postId);
        Task<bool> CommentExistsAsync(int commentId);
        Task<bool> IsAuthorOrPostAuthorAsync(int commentId, string userId);
    }
} 