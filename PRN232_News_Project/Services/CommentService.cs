using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Hubs;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHubContext<NewsHub> _hubContext;

        public CommentService(
            ICommentRepository commentRepository,
            IPostRepository postRepository,
            UserManager<IdentityUser> userManager,
            IMapper mapper,
            IHubContext<NewsHub> hubContext)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _userManager = userManager;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<CommentsResponseDTO> GetCommentsByPostIdAsync(int postId)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                return new CommentsResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bài viết không tồn tại"
                };
            }

            var comments = await _commentRepository.GetCommentsByPostIdAsync(postId);
            var commentDtos = new List<CommentDTO>();

            foreach (var comment in comments)
            {
                var commentDto = _mapper.Map<CommentDTO>(comment);
                
                // Lấy các reply cho comment này - RECURSIVE để lấy tất cả replies multi-level
                commentDto.Replies = await GetRepliesRecursiveAsync(comment.CommentId);
                
                commentDtos.Add(commentDto);
            }

            return new CommentsResponseDTO
            {
                IsSuccess = true,
                Comments = commentDtos
            };
        }

        public async Task<CommentResponseDTO> GetCommentByIdAsync(int commentId)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            if (comment == null)
            {
                return new CommentResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bình luận không tồn tại"
                };
            }

            var commentDto = _mapper.Map<CommentDTO>(comment);
            
            // Lấy các reply cho comment này nếu là comment gốc
            if (comment.ParentCommentId == null)
            {
                var replies = await _commentRepository.GetRepliesByCommentIdAsync(comment.CommentId);
                commentDto.Replies = _mapper.Map<List<CommentDTO>>(replies);
            }

            return new CommentResponseDTO
            {
                IsSuccess = true,
                Comment = commentDto
            };
        }

        public async Task<CommentResponseDTO> CreateCommentAsync(CommentCreateDTO commentDto, string userId)
        {
            var post = await _postRepository.GetByIdAsync(commentDto.PostId);
            if (post == null)
            {
                return new CommentResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bài viết không tồn tại"
                };
            }

            // Kiểm tra nếu là reply, thì comment cha phải tồn tại
            if (commentDto.ParentCommentId.HasValue)
            {
                var parentExists = await _commentRepository.CommentExistsAsync(commentDto.ParentCommentId.Value);
                if (!parentExists)
                {
                    return new CommentResponseDTO
                    {
                        IsSuccess = false,
                        Message = "Bình luận cha không tồn tại"
                    };
                }
            }

            var comment = new Comment
            {
                PostId = commentDto.PostId,
                AuthorId = userId,
                ParentCommentId = commentDto.ParentCommentId,
                Content = commentDto.Content,
                CreatedAt = DateTime.Now
            };

            var createdComment = await _commentRepository.CreateCommentAsync(comment);
            
            // Lấy thông tin user để hiển thị tên
            var user = await _userManager.FindByIdAsync(userId);
            
            var commentResponse = _mapper.Map<CommentDTO>(createdComment);
            commentResponse.AuthorName = user?.UserName ?? "Unknown";
            commentResponse.Replies = new List<CommentDTO>();

            // Gửi thông báo realtime qua SignalR
            await _hubContext.Clients.Group($"post_{commentDto.PostId}")
                .SendAsync("ReceiveComment", commentResponse);

            return new CommentResponseDTO
            {
                IsSuccess = true,
                Message = "Bình luận đã được tạo thành công",
                Comment = commentResponse
            };
        }

        public async Task<CommentResponseDTO> UpdateCommentAsync(int commentId, CommentUpdateDTO commentDto, string userId)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            if (comment == null)
            {
                return new CommentResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bình luận không tồn tại"
                };
            }

            // Chỉ tác giả của comment mới được phép cập nhật
            if (comment.AuthorId != userId)
            {
                return new CommentResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền cập nhật bình luận này"
                };
            }

            comment.Content = commentDto.Content;
            var updatedComment = await _commentRepository.UpdateCommentAsync(comment);
            var commentResponse = _mapper.Map<CommentDTO>(updatedComment);

            // Gửi thông báo realtime qua SignalR
            await _hubContext.Clients.Group($"post_{comment.PostId}")
                .SendAsync("UpdateComment", commentResponse);

            return new CommentResponseDTO
            {
                IsSuccess = true,
                Message = "Bình luận đã được cập nhật thành công",
                Comment = commentResponse
            };
        }

        public async Task<ApiResponseDTO> DeleteCommentAsync(int commentId, string userId, IEnumerable<string> userRoles)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            if (comment == null)
            {
                return new ApiResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bình luận không tồn tại"
                };
            }

            // Kiểm tra quyền xóa comment:
            // 1. Người dùng là tác giả của comment
            // 2. Người dùng là tác giả của bài viết
            // 3. Người dùng là Admin hoặc Manager
            bool canDelete = comment.AuthorId == userId || 
                             comment.Post.AuthorId == userId || 
                             userRoles.Any(r => r == "Admin" || r == "Manager");

            if (!canDelete)
            {
                return new ApiResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bạn không có quyền xóa bình luận này"
                };
            }

            int postId = comment.PostId;
            var success = await _commentRepository.DeleteCommentAsync(commentId);
            if (!success)
            {
                return new ApiResponseDTO
                {
                    IsSuccess = false,
                    Message = "Xóa bình luận thất bại"
                };
            }

            // Gửi thông báo realtime qua SignalR
            await _hubContext.Clients.Group($"post_{postId}")
                .SendAsync("DeleteComment", commentId);

            return new ApiResponseDTO
            {
                IsSuccess = true,
                Message = "Bình luận đã được xóa thành công"
            };
        }
        
        // Helper method để lấy replies recursive
        private async Task<List<CommentDTO>> GetRepliesRecursiveAsync(int commentId)
        {
            var replies = await _commentRepository.GetRepliesByCommentIdAsync(commentId);
            var replyDtos = new List<CommentDTO>();
            
            foreach (var reply in replies)
            {
                var replyDto = _mapper.Map<CommentDTO>(reply);
                
                // Lấy sub-replies của reply này (nếu có)
                replyDto.Replies = await GetRepliesRecursiveAsync(reply.CommentId);
                
                replyDtos.Add(replyDto);
            }
            
            return replyDtos;
        }
    }
} 