using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Hubs;
using PRN232_News_Project.Interfaces;
using PRN232_News_Project.Models;

namespace PRN232_News_Project.Services
{
    public class PostLikeService : IPostLikeService
    {
        private readonly IPostLikeRepository _likeRepository;
        private readonly IPostRepository _postRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHubContext<NewsHub> _hubContext;

        public PostLikeService(
            IPostLikeRepository likeRepository,
            IPostRepository postRepository,
            UserManager<IdentityUser> userManager,
            IMapper mapper,
            IHubContext<NewsHub> hubContext)
        {
            _likeRepository = likeRepository;
            _postRepository = postRepository;
            _userManager = userManager;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<PostLikesResponseDTO> GetLikesByPostIdAsync(int postId)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                return new PostLikesResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bài viết không tồn tại"
                };
            }

            var likes = await _likeRepository.GetLikesByPostIdAsync(postId);
            var totalLikes = await _likeRepository.GetLikesCountByPostIdAsync(postId);

            return new PostLikesResponseDTO
            {
                IsSuccess = true,
                Likes = _mapper.Map<List<PostLikeDTO>>(likes),
                TotalLikes = totalLikes
            };
        }

        public async Task<PostLikeResponseDTO> ToggleLikeAsync(PostLikeCreateDTO likeDto, string userId)
        {
            var post = await _postRepository.GetByIdAsync(likeDto.PostId);
            if (post == null)
            {
                return new PostLikeResponseDTO
                {
                    IsSuccess = false,
                    Message = "Bài viết không tồn tại"
                };
            }

            // Kiểm tra xem người dùng đã like bài viết chưa
            var existingLike = await _likeRepository.GetLikeByPostAndUserAsync(likeDto.PostId, userId);
            bool isLiked;
            
            if (existingLike != null)
            {
                // Nếu đã like, thì xóa like (unlike)
                await _likeRepository.DeleteLikeAsync(existingLike.LikeId);
                isLiked = false;
            }
            else
            {
                // Nếu chưa like, thì tạo like mới
                var like = new PostLike
                {
                    PostId = likeDto.PostId,
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };

                await _likeRepository.CreateLikeAsync(like);
                isLiked = true;
            }
            
            var totalLikes = await _likeRepository.GetLikesCountByPostIdAsync(likeDto.PostId);
            
            // Gửi thông báo realtime qua SignalR
            await _hubContext.Clients.Group($"post_{likeDto.PostId}")
                .SendAsync("UpdateLikes", new { postId = likeDto.PostId, totalLikes, isLiked });
            
            return new PostLikeResponseDTO
            {
                IsSuccess = true,
                Message = isLiked ? "Đã thích bài viết" : "Đã bỏ thích bài viết",
                TotalLikes = totalLikes,
                IsLiked = isLiked
            };
        }
    }
} 