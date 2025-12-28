using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using System.Security.Claims;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ODataController
    {
        private readonly IPostService _postService;
        private readonly ILogger<PostsController> _logger;

        public PostsController(IPostService postService, ILogger<PostsController> logger)
        {
            _postService = postService;
            _logger = logger;
        }

        // GET: api/Posts (for paginated results)
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<PostDTO>>> GetPosts([FromQuery] PostFilterDTO filter)
        {
            try
            {
                _logger.LogInformation("=== GetPosts Request ===");
                _logger.LogInformation($"Filter - SearchTerm: {filter?.SearchTerm}");
                _logger.LogInformation($"Filter - CategoryId: {filter?.CategoryId}");
                _logger.LogInformation($"Filter - TagIds: {string.Join(",", filter?.TagIds ?? new List<string>())}");
                _logger.LogInformation($"Filter - FromDate: {filter?.FromDate}");
                _logger.LogInformation($"Filter - ToDate: {filter?.ToDate}");
                _logger.LogInformation($"Filter - SortBy: {filter?.SortBy}");
                _logger.LogInformation($"Filter - SortDesc: {filter?.SortDesc}");
                _logger.LogInformation($"Request Query String: {Request.QueryString}");

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Nếu không có filter, sử dụng filter mặc định sắp xếp theo mới nhất
                if (filter == null)
                {
                    filter = new PostFilterDTO
                    {
                        SortBy = "CreatedAt",
                        SortDesc = true,
                        Page = 1,
                        PageSize = 100
                    };
                }
                else
                {
                    // Đảm bảo mặc định sắp xếp theo mới nhất nếu không có SortBy
                    if (string.IsNullOrEmpty(filter.SortBy))
                    {
                        filter.SortBy = "CreatedAt";
                        filter.SortDesc = true;
                    }
                    
                    // Đảm bảo có page và pageSize
                    if (filter.Page <= 0) filter.Page = 1;
                    if (filter.PageSize <= 0) filter.PageSize = 100;
                }

                var posts = await _postService.GetAllPostsAsync(filter);
                _logger.LogInformation($"Returned {posts.Items.Count} posts out of {posts.TotalItems} total");
                return Ok(posts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPosts");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Posts/odata (Endpoint đơn giản để test search)
        [HttpGet("odata")]
        public async Task<ActionResult<PagedResultDTO<PostDTO>>> GetPostsOData([FromQuery] PostFilterDTO filter)
        {
            try
            {
                _logger.LogInformation("=== OData Search Request ===");
                _logger.LogInformation($"Filter - SearchTerm: {filter?.SearchTerm}");
                _logger.LogInformation($"Filter - CategoryId: {filter?.CategoryId}");
                _logger.LogInformation($"Filter - TagId: {filter?.TagId}");
                _logger.LogInformation($"Filter - AuthorId: {filter?.AuthorId}");
                _logger.LogInformation($"Filter - IsPublished: {filter?.IsPublished}");
                _logger.LogInformation($"Filter - FromDate: {filter?.FromDate}");
                _logger.LogInformation($"Filter - ToDate: {filter?.ToDate}");
                _logger.LogInformation($"Filter - SortBy: {filter?.SortBy}");
                _logger.LogInformation($"Filter - SortDesc: {filter?.SortDesc}");
                _logger.LogInformation($"Request Query String: {Request.QueryString}");

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var posts = await _postService.GetAllPostsAsync(filter);
                _logger.LogInformation($"Returned {posts.Items.Count} posts out of {posts.TotalItems} total");
                return Ok(posts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OData GetPostsOData");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Posts/all
        [HttpGet("all")]
        [EnableQuery]
        public IQueryable<PostDTO> GetAllPosts()
        {
            try
            {
                // Lấy IQueryable trực tiếp để OData có thể filter trên database
                var postsQuery = _postService.GetAllPostsQueryable();
                return postsQuery;
            }
            catch (Exception ex)
            {
                // Log error và trả về empty queryable
                Console.WriteLine($"Error in GetAllPosts: {ex.Message}");
                return Enumerable.Empty<PostDTO>().AsQueryable();
            }
        }

        // GET: api/Posts/filtered - Endpoint cũ cho backward compatibility
        [HttpGet("filtered")]
        public async Task<ActionResult<PagedResultDTO<PostDTO>>> GetAllPostsFiltered([FromQuery] PostFilterDTO filter)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var posts = await _postService.GetAllPostsAsync(filter);
            return Ok(posts);
        }

        // GET: api/Posts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PostDTO>> GetPost(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);

            if (post == null)
            {
                return NotFound();
            }

            return Ok(post);
        }

        // GET: api/Posts/Author/{authorId}
        [HttpGet("Author/{authorId}")]
        public async Task<ActionResult<IEnumerable<PostDTO>>> GetPostsByAuthor(string authorId)
        {
            var posts = await _postService.GetPostsByAuthorIdAsync(authorId);
            return Ok(posts);
        }

        // GET: api/Posts/MyPosts
        [HttpGet("MyPosts")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PostDTO>>> GetMyPosts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var posts = await _postService.GetPostsByAuthorIdAsync(userId);
            return Ok(posts);
        }

        // GET: api/Posts/Category/{categoryId}
        [HttpGet("Category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<PostDTO>>> GetPostsByCategory(int categoryId)
        {
            var posts = await _postService.GetPostsByCategoryIdAsync(categoryId);
            return Ok(posts);
        }

        // GET: api/Posts/Tag/{tagId}
        [HttpGet("Tag/{tagId}")]
        public async Task<ActionResult<IEnumerable<PostDTO>>> GetPostsByTag(int tagId)
        {
            var posts = await _postService.GetPostsByTagIdAsync(tagId);
            return Ok(posts);
        }

        // POST: api/Posts
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Writer,Reader")]
        public async Task<ActionResult> CreatePost([FromBody] PostCreateDTO postDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = "Dữ liệu không hợp lệ",
                    Errors = ModelState.SelectMany(x => x.Value.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var createdPost = await _postService.CreatePostAsync(postDto, userId);
                
                return Ok(new ApiResponseDTO 
                { 
                    IsSuccess = true, 
                    Message = "Bài viết đã được tạo thành công",
                    Data = createdPost
                });
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = "Đã xảy ra lỗi khi tạo bài viết"
                });
            }
        }

        // PUT: api/Posts
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdatePost([FromBody] PostUpdateDTO postDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = "Dữ liệu không hợp lệ",
                    Errors = ModelState.SelectMany(x => x.Value.Errors.Select(e => e.ErrorMessage)).ToList()
                });
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var updatedPost = await _postService.UpdatePostAsync(postDto, userId);

                if (updatedPost == null)
                {
                    return NotFound(new ApiResponseDTO 
                    { 
                        IsSuccess = false, 
                        Message = "Không tìm thấy bài viết"
                    });
                }

                return Ok(new ApiResponseDTO 
                { 
                    IsSuccess = true, 
                    Message = "Bài viết đã được cập nhật thành công",
                    Data = updatedPost
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponseDTO 
                { 
                    IsSuccess = false, 
                    Message = "Đã xảy ra lỗi khi cập nhật bài viết"
                });
            }
        }

        // DELETE: api/Posts/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePost(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _postService.DeletePostAsync(id, userId);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // PATCH: api/Posts/TogglePublish/5
        [HttpPatch("TogglePublish/{id}")]
        [Authorize]
        public async Task<IActionResult> TogglePublishStatus(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _postService.TogglePostPublishStatusAsync(id, userId);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET: api/Posts/5/Images
        [HttpGet("{postId}/Images")]
        public async Task<ActionResult<IEnumerable<PostImageDTO>>> GetPostImages(int postId)
        {
            var images = await _postService.GetPostImagesAsync(postId);
            return Ok(images);
        }

        // GET: api/Posts/5/DefaultImage
        [HttpGet("{postId}/DefaultImage")]
        public async Task<ActionResult<PostImageDTO>> GetPostDefaultImage(int postId)
        {
            var defaultImage = await _postService.GetDefaultImageAsync(postId);
            
            if (defaultImage == null)
            {
                return NotFound();
            }
            
            return Ok(defaultImage);
        }

        // POST: api/Posts/5/Images
        [HttpPost("{postId}/Images")]
        [Authorize]
        public async Task<ActionResult<PostImageDTO>> AddPostImage(int postId, [FromBody] PostImageCreateDTO imageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                // Kiểm tra quyền
                if (!await _postService.IsPostAuthorAsync(postId, userId))
                {
                    return Forbid();
                }
                
                var image = await _postService.AddPostImageAsync(postId, imageDto);
                return CreatedAtAction(nameof(GetPostImages), new { postId }, image);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Posts/5/Images
        [HttpPut("{postId}/Images/{imageId}")]
        [Authorize]
        public async Task<IActionResult> UpdatePostImage(int postId, int imageId, [FromBody] PostImageUpdateDTO imageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Đảm bảo ID khớp với đường dẫn
            if (!imageDto.PostImageId.HasValue || imageDto.PostImageId.Value != imageId)
            {
                imageDto.PostImageId = imageId;
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _postService.UpdatePostImageAsync(postId, imageDto, userId);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // DELETE: api/Posts/5/Images/10
        [HttpDelete("{postId}/Images/{imageId}")]
        [Authorize]
        public async Task<IActionResult> DeletePostImage(int postId, int imageId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _postService.DeletePostImageAsync(imageId, userId);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // PATCH: api/Posts/5/Images/10/SetDefault
        [HttpPatch("{postId}/Images/{imageId}/SetDefault")]
        [Authorize]
        public async Task<IActionResult> SetDefaultImage(int postId, int imageId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _postService.SetDefaultImageAsync(postId, imageId, userId);

                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
} 