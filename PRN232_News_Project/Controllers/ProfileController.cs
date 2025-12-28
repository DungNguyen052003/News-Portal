using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Chỉ cần đăng nhập, không cần role cụ thể
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/Profile/{id} - Lấy thông tin profile
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetProfile(string id)
        {
            // Kiểm tra quyền truy cập: chỉ có thể xem profile của chính mình hoặc Admin
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userRoles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();
            
            if (string.IsNullOrEmpty(currentUserId) || (currentUserId != id && !userRoles.Contains("Admin")))
            {
                return Forbid("Bạn chỉ có thể xem thông tin cá nhân của chính mình.");
            }

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponseDTO.Failure("Không tìm thấy người dùng"));
            }

            return Ok(user);
        }

        // PUT: api/Profile/{id} - Cập nhật profile
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDTO>> UpdateProfile(string id, [FromBody] UpdateProfileDTO updateProfileDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra quyền truy cập: chỉ có thể update profile của chính mình
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId) || currentUserId != id)
            {
                return Forbid("Bạn chỉ có thể cập nhật thông tin cá nhân của chính mình.");
            }

            var result = await _userService.UpdateProfileAsync(id, updateProfileDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
