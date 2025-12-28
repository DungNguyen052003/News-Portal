using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Users
{
    public class CreateModel : PageModel
    {
        private readonly UserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateModel(UserService userService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public CreateUserViewModel UserViewModel { get; set; } = new CreateUserViewModel();

        [BindProperty]
        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<SelectListItem> AvailableRoles { get; set; } = new List<SelectListItem>();

        public string ErrorMessage { get; set; }
        public string RolesErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Kiểm tra quyền Admin
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Account/Login");
            }

            var user = JsonSerializer.Deserialize<UserViewModel>(userJson);
            if (user == null || !user.Roles.Contains("Admin"))
            {
                return RedirectToPage("/Index");
            }

            await LoadRolesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Kiểm tra xem có vai trò nào được chọn không
            if (SelectedRoles == null || !SelectedRoles.Any())
            {
                RolesErrorMessage = "Phải chọn ít nhất một vai trò";
                await LoadRolesAsync();
                return Page();
            }

            // Gán các vai trò đã chọn vào UserViewModel
            UserViewModel.Roles = SelectedRoles;

            if (!ModelState.IsValid)
            {
                await LoadRolesAsync();
                return Page();
            }

            try
            {
                var result = await _userService.CreateUserAsync(UserViewModel);
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Tạo người dùng mới thành công";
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
                ErrorMessage = $"Lỗi khi tạo người dùng: {ex.Message}";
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