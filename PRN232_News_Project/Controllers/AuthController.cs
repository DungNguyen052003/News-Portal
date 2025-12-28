using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using System.Security.Claims;

namespace PRN232_News_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, UserManager<IdentityUser> userManager, IConfiguration configuration)
        {
            _authService = authService;
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(model);
            if (result == null || !result.IsSuccess)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);
            if (result == null || !result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        [Route("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return BadRequest("UserId và Token không được để trống");

            var result = await _authService.ConfirmEmailAsync(userId, token);
            
            if (!result.IsSuccess)
                return BadRequest(result);

            // Chuyển hướng đến trang login của frontend với port 7033
            var frontendUrl = "https://localhost:7133";
            return Redirect($"{frontendUrl}/Account/Login?confirmed=true");
        }

        [HttpPost]
        [Route("resend-email-confirmation")]
        public async Task<IActionResult> ResendEmailConfirmation([FromBody] ResendEmailConfirmationDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.ResendEmailConfirmationTokenAsync(model.Email);
            
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost]
        [Route("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDTO model)
        {
            if (string.IsNullOrEmpty(model.IdToken))
                return BadRequest(new { IsSuccess = false, Message = "IdToken không được để trống" });

            var result = await _authService.GoogleLoginAsync(model.IdToken);
            
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        [Route("user-roles/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserRoles(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(new { IsSuccess = false, Message = "UserId không được để trống" });

            // Kiểm tra nếu user đang đăng nhập không phải là user được yêu cầu và không phải admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");
            
            if (currentUserId != userId && !isAdmin)
                return Forbid();

            var roles = await _authService.GetUserRolesAsync(userId);
            
            return Ok(new { IsSuccess = true, Roles = roles });
        }
    }

    public class GoogleLoginDTO
    {
        public string IdToken { get; set; } = null!;
    }
} 