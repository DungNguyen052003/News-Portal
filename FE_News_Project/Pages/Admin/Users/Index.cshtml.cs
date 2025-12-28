using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Users
{
    public class IndexModel : PageModel
    {
        private readonly UserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(UserService userService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        public List<UserViewModel> Users { get; set; } = new List<UserViewModel>();
        
        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                // Kiểm tra quyền Admin
                var userJson = HttpContext.Session.GetString("User");
                if (string.IsNullOrEmpty(userJson))
                {
                    ErrorMessage = "Không tìm thấy thông tin người dùng trong session. Vui lòng đăng nhập lại.";
                    return RedirectToPage("/Account/Login");
                }

                var user = JsonSerializer.Deserialize<UserViewModel>(userJson);
                if (user == null)
                {
                    ErrorMessage = "Không thể đọc thông tin người dùng từ session.";
                    return RedirectToPage("/Account/Login");
                }
                
                if (!user.Roles.Contains("Admin"))
                {
                    ErrorMessage = "Bạn không có quyền truy cập trang này.";
                    return RedirectToPage("/Index");
                }

                var token = HttpContext.Session.GetString("JWTToken");
                if (string.IsNullOrEmpty(token))
                {
                    ErrorMessage = "Không tìm thấy token xác thực. Vui lòng đăng nhập lại.";
                    return RedirectToPage("/Account/Login");
                }
                
                Console.WriteLine($"Token: {token}");
                Console.WriteLine($"User roles: {string.Join(", ", user.Roles)}");

                Users = await _userService.GetAllUsersAsync();
                
                if (Users == null || !Users.Any())
                {
                    Console.WriteLine("Không có người dùng nào được trả về từ API.");
                }
                else
                {
                    Console.WriteLine($"Số lượng người dùng: {Users.Count}");
                }
                
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải danh sách người dùng: {ex.Message}";
                if (ex.InnerException != null)
                {
                    ErrorMessage += $" - {ex.InnerException.Message}";
                }
                Console.WriteLine($"Exception: {ex}");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            try
            {
                var result = await _userService.DeactivateUserAsync(id);
                if (result.IsSuccess)
                {
                    SuccessMessage = "Vô hiệu hóa người dùng thành công";
                }
                else
                {
                    ErrorMessage = result.Message;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi vô hiệu hóa người dùng: {ex.Message}";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostActivateAsync(string id)
        {
            try
            {
                var result = await _userService.ActivateUserAsync(id);
                if (result.IsSuccess)
                {
                    SuccessMessage = "Kích hoạt người dùng thành công";
                }
                else
                {
                    ErrorMessage = result.Message;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi kích hoạt người dùng: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
} 