using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using System.Security.Claims;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET: api/comment/post/{postId}
        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetCommentsByPostId(int postId)
        {
            var result = await _commentService.GetCommentsByPostIdAsync(postId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        // GET: api/comment/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(int id)
        {
            var result = await _commentService.GetCommentByIdAsync(id);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        // POST: api/comment
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromBody] CommentCreateDTO commentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDTO { IsSuccess = false, Message = "Không thể xác định người dùng" });

            var result = await _commentService.CreateCommentAsync(commentDto, userId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetCommentById), new { id = result.Comment!.CommentId }, result);
        }

        // PUT: api/comment/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentUpdateDTO commentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDTO { IsSuccess = false, Message = "Không thể xác định người dùng" });

            var result = await _commentService.UpdateCommentAsync(id, commentDto, userId);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        // DELETE: api/comment/{id}
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponseDTO { IsSuccess = false, Message = "Không thể xác định người dùng" });

            var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);

            var result = await _commentService.DeleteCommentAsync(id, userId, userRoles);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
} 