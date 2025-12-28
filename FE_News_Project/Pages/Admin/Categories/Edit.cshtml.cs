using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Categories
{
    public class EditModel : PageModel
    {
        private readonly CategoryService _categoryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EditModel(CategoryService categoryService, IHttpContextAccessor httpContextAccessor)
        {
            _categoryService = categoryService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public CategoryUpdateViewModel CategoryViewModel { get; set; } = new CategoryUpdateViewModel();

        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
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
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    return NotFound();
                }

                CategoryViewModel = new CategoryUpdateViewModel
                {
                    CategoryId = category.CategoryId,
                    Name = category.Name
                };

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải thông tin danh mục: {ex.Message}";
                return RedirectToPage("./Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var result = await _categoryService.UpdateCategoryAsync(CategoryViewModel);
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Cập nhật danh mục thành công";
                    return RedirectToPage("./Index");
                }
                else
                {
                    ErrorMessage = result.Message;
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi cập nhật danh mục: {ex.Message}";
                return Page();
            }
        }
    }
} 