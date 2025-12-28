using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Users
{
    public class EditModel : PageModel
    {
        private readonly UserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EditModel(UserService userService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public EditUserViewModel UserViewModel { get; set; } = new EditUserViewModel();

        [BindProperty]
        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<SelectListItem> AvailableRoles { get; set; } = new List<SelectListItem>();

        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            // Kiểm tra quyền Admin
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Account/Login");
            }

            var currentUser = JsonSerializer.Deserialize<UserViewModel>(userJson);
            if (currentUser == null || !currentUser.Roles.Contains("Admin"))
            {
                return RedirectToPage("/Index");
            }

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound();
                }

                UserViewModel = new EditUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = user.Roles,
                    IsActive = user.IsActive
                };

                SelectedRoles = user.Roles ?? new List<string>();

                await LoadRolesAsync();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải thông tin người dùng: {ex.Message}";
                return RedirectToPage("./Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Gán các role đã chọn vào UserViewModel
            UserViewModel.Roles = SelectedRoles ?? new List<string>();
            
            // Kiểm tra xem có ít nhất một vai trò được chọn
            if (UserViewModel.Roles.Count == 0)
            {
                ModelState.AddModelError("SelectedRoles", "Phải chọn ít nhất một vai trò");
                await LoadRolesAsync();
                return Page();
            }

            // Xác định có cập nhật mật khẩu hay không
            bool updatePassword = !string.IsNullOrEmpty(UserViewModel.Password);

            // Nếu không cập nhật mật khẩu, bỏ qua validation cho mật khẩu
            if (!updatePassword)
            {
                ModelState.Remove("UserViewModel.Password");
                ModelState.Remove("UserViewModel.ConfirmPassword");
            }
            else
            {
                // Kiểm tra validation cho mật khẩu nếu có nhập
                if (string.IsNullOrEmpty(UserViewModel.ConfirmPassword) || 
                    UserViewModel.Password != UserViewModel.ConfirmPassword)
                {
                    ModelState.AddModelError("UserViewModel.ConfirmPassword", "Mật khẩu và xác nhận mật khẩu không khớp");
                    await LoadRolesAsync();
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return Page();
            }

            try
            {
                ApiResponse result;
                
                // Luôn cập nhật thông tin cơ bản trước
                result = await _userService.UpdateUserInfoAsync(UserViewModel.Id, UserViewModel);
                
                // Nếu cập nhật thông tin thành công và có yêu cầu cập nhật mật khẩu
                if (result.IsSuccess && updatePassword)
                {
                    // Cập nhật mật khẩu riêng
                    var passwordResult = await _userService.UpdatePasswordAsync(
                        UserViewModel.Id, 
                        UserViewModel.Password, 
                        UserViewModel.ConfirmPassword);
                    
                    // Nếu cập nhật mật khẩu thất bại, ghi đè kết quả
                    if (!passwordResult.IsSuccess)
                    {
                        result = passwordResult;
                    }
                }
                
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Cập nhật người dùng thành công";
                    return RedirectToPage("./Index");
                }
                else
                {
                    ErrorMessage = result.Message;
                    await LoadRolesAsync();
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi cập nhật người dùng: {ex.Message}";
                Console.WriteLine($"Exception: {ex}");
                await LoadRolesAsync();
                return Page();
            }
        }

        private async Task LoadRolesAsync()
        {
            try
            {
                var roles = await _userService.GetAllRolesAsync();
                AvailableRoles = roles.Select(r => new SelectListItem { Value = r, Text = r }).ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải danh sách vai trò: {ex.Message}";
            }
        }
    }
} 