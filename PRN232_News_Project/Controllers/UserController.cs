using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<UserListDTO>> GetUsers(
            [FromQuery] int pageIndex = 1, 
            [FromQuery] int pageSize = 10, 
            [FromQuery] string? searchTerm = null)
        {
            var users = await _userService.GetUsersAsync(pageIndex, pageSize, searchTerm);
            return Ok(users);
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<UserDTO>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetUser(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(ApiResponseDTO.Failure("Không tìm thấy người dùng"));
            }

            return Ok(user);
        }

        // Endpoint để user lấy thông tin profile của chính mình
        [HttpGet("{id}/profile")]
        [Authorize] // Chỉ cần đăng nhập, không cần role Admin
        public async Task<ActionResult<UserDTO>> GetUserProfile(string id)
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

        [HttpPost]
        public async Task<ActionResult<ApiResponseDTO>> CreateUser([FromBody] CreateUserDTO createUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.CreateUserAsync(createUserDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDTO>> UpdateUser(string id, [FromBody] UpdateUserDTO updateUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.UpdateUserAsync(id, updateUserDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // Endpoint mới chỉ để cập nhật thông tin cơ bản
        [HttpPut("{id}/info")]
        public async Task<ActionResult<ApiResponseDTO>> UpdateUserInfo(string id, [FromBody] UpdateUserInfoDTO updateUserInfoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.UpdateUserInfoAsync(id, updateUserInfoDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // Endpoint mới chỉ để cập nhật mật khẩu
        [HttpPut("{id}/password")]
        public async Task<ActionResult<ApiResponseDTO>> UpdatePassword(string id, [FromBody] UpdatePasswordDTO updatePasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.UpdatePasswordAsync(id, updatePasswordDto);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // Endpoint mới để cập nhật profile của user
        [HttpPut("{id}/profile")]
        [Authorize] // Chỉ cần đăng nhập, không cần role Admin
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

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDTO>> DeactivateUser(string id)
        {
            var result = await _userService.DeactivateUserAsync(id);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("{id}/activate")]
        public async Task<ActionResult<ApiResponseDTO>> ActivateUser(string id)
        {
            var result = await _userService.ActivateUserAsync(id);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("{id}/roles")]
        public async Task<ActionResult<ApiResponseDTO>> AssignRoles(string id, [FromBody] List<string> roles)
        {
            var result = await _userService.AssignRolesAsync(id, roles);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("roles")]
        public async Task<ActionResult<List<string>>> GetAllRoles()
        {
            var roles = await _userService.GetAllRolesAsync();
            return Ok(roles);
        }
    }
} 