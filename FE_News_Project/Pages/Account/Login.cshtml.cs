using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FE_News_Project.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AuthService _authService;
        private readonly IConfiguration _configuration;

        [BindProperty]
        public LoginViewModel Input { get; set; } = new LoginViewModel();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public LoginModel(AuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }

        public void OnGet(bool? confirmed)
        {
            // Kiểm tra nếu người dùng đến từ trang xác nhận email
            if (confirmed == true)
            {
                SuccessMessage = "Xác thực email thành công! Bạn có thể đăng nhập ngay bây giờ.";
            }

            // Kiểm tra nếu người dùng đã đăng nhập
            if (_authService.IsAuthenticated())
            {
                Response.Redirect("/");
            }

            // Lấy Google Client ID từ cấu hình
            ViewData["GoogleClientId"] = _configuration["GoogleAuth:ClientId"];
            ViewData["ShowSidebar"] = false;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ViewData["ShowSidebar"] = false;
            
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await _authService.LoginAsync(Input);

            if (result != null && result.IsSuccess)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                ErrorMessage = result?.Message ?? "Đăng nhập thất bại. Vui lòng thử lại.";
                ViewData["GoogleClientId"] = _configuration["GoogleAuth:ClientId"];
                return Page();
            }
        }
        
        public async Task<IActionResult> OnPostGoogleLoginAsync([FromBody] string idToken, string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (string.IsNullOrEmpty(idToken))
            {
                return BadRequest("Token không hợp lệ");
            }

            var result = await _authService.GoogleLoginAsync(idToken);

            if (result == null || !result.IsSuccess)
            {
                return BadRequest(result?.Message ?? "Đăng nhập không thành công");
            }

            return LocalRedirect(returnUrl);
        }
    }
} 