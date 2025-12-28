using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public ProfileModel(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [BindProperty]
        public ProfileViewModel Profile { get; set; } = new ProfileViewModel();

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để truy cập trang này.";
                return RedirectToPage("/Account/Login", new { returnUrl = "/Account/Profile" });
            }

            try
            {
                // Lấy thông tin từ TempData nếu có
                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"].ToString() ?? string.Empty;
                
                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"].ToString() ?? string.Empty;

                // Lấy thông tin người dùng hiện tại
                var userId = _authService.GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["ErrorMessage"] = "Không thể xác định người dùng hiện tại.";
                    return RedirectToPage("/Account/Login");
                }

                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin người dùng.";
                    return RedirectToPage("/Account/Login");
                }

                // Điền thông tin vào Profile
                Profile = new ProfileViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = user.Roles
                };

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Đã xảy ra lỗi khi tải thông tin: {ex.Message}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để thực hiện thao tác này.";
                return RedirectToPage("/Account/Login");
            }

            // Xóa validation cho mật khẩu nếu không có thay đổi
            if (string.IsNullOrEmpty(Profile.NewPassword))
            {
                ModelState.Remove("Profile.NewPassword");
                ModelState.Remove("Profile.ConfirmNewPassword");
            }

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Vui lòng kiểm tra lại thông tin đã nhập.";
                return Page();
            }

            try
            {
                var userId = _authService.GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["ErrorMessage"] = "Không thể xác định người dùng hiện tại.";
                    return RedirectToPage("/Account/Login");
                }

                var result = await _userService.UpdateProfileAsync(userId, Profile);
                
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin cá nhân thành công!";
                    return RedirectToPage();
                }
                else
                {
                    ErrorMessage = result.Message ?? "Đã xảy ra lỗi khi cập nhật thông tin.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return Page();
            }
        }
    }
}
