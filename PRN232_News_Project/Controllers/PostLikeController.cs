using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostLikeController : ControllerBase
    {
        private readonly IPostLikeService _postLikeService;

        public PostLikeController(IPostLikeService postLikeService)
        {
            _postLikeService = postLikeService;
        }

        // GET: api/postlike/post/{postId}
        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetLikesByPostId(int postId)
        {
            var result = await _postLikeService.GetLikesByPostIdAsync(postId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        // POST: api/postlike/toggle
        [HttpPost("toggle")]
        [Authorize]
        public async Task<IActionResult> ToggleLike([FromBody] PostLikeCreateDTO likeDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDTO { IsSuccess = false, Message = "Không thể xác định người dùng" });

            var result = await _postLikeService.ToggleLikeAsync(likeDto, userId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
} 