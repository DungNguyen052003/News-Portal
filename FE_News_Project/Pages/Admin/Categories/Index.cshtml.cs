using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Categories
{
    public class IndexModel : PageModel
    {
        private readonly CategoryService _categoryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(CategoryService categoryService, IHttpContextAccessor httpContextAccessor)
        {
            _categoryService = categoryService;
            _httpContextAccessor = httpContextAccessor;
        }

        public CategoryListViewModel CategoryList { get; set; } = new CategoryListViewModel();
        
        [TempData]
        public string ErrorMessage { get; set; }
        
        [TempData]
        public string SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Kiểm tra quyền Admin hoặc Manager
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Account/Login");
            }

            var user = JsonSerializer.Deserialize<UserViewModel>(userJson);
            if (user == null || (!user.Roles.Contains("Admin") && !user.Roles.Contains("Manager")))
            {
                return RedirectToPage("/Index");
            }

            try
            {
                CategoryList = await _categoryService.GetAllCategoriesAsync();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải danh sách danh mục: {ex.Message}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);
                if (result != null && result.IsSuccess)
                {
                    SuccessMessage = "Xóa danh mục thành công";
                }
                else
                {
                    ErrorMessage = result?.Message ?? "Có lỗi xảy ra khi xóa danh mục";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi xóa danh mục: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
} 