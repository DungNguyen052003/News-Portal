using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface ICommentService
    {
        Task<CommentsResponseDTO> GetCommentsByPostIdAsync(int postId);
        Task<CommentResponseDTO> GetCommentByIdAsync(int commentId);
        Task<CommentResponseDTO> CreateCommentAsync(CommentCreateDTO commentDto, string userId);
        Task<CommentResponseDTO> UpdateCommentAsync(int commentId, CommentUpdateDTO commentDto, string userId);
        Task<ApiResponseDTO> DeleteCommentAsync(int commentId, string userId, IEnumerable<string> userRoles);
    }
} 