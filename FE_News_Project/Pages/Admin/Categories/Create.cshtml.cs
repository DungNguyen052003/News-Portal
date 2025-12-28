using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Categories
{
    public class CreateModel : PageModel
    {
        private readonly CategoryService _categoryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateModel(CategoryService categoryService, IHttpContextAccessor httpContextAccessor)
        {
            _categoryService = categoryService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public CategoryCreateViewModel CategoryViewModel { get; set; } = new CategoryCreateViewModel();

        [TempData]
        public string ErrorMessage { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        public IActionResult OnGet()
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

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Ghi log thông tin danh mục trước khi gửi đến API
                Console.WriteLine($"Sending category to API: Name={CategoryViewModel.Name}");
                
                var result = await _categoryService.CreateCategoryAsync(CategoryViewModel);
                
                // Ghi log kết quả API
                Console.WriteLine($"API result: IsSuccess={result?.IsSuccess}, Message={result?.Message}");
                
                // Nếu API trả về thành công hoặc danh mục đã được tạo (kiểm tra trong CategoryService)
                if (result != null && result.IsSuccess)
                {
                    SuccessMessage = "Tạo danh mục mới thành công";
                    return RedirectToPage("./Index");
                }
                
                // Kiểm tra thêm xem danh mục có thể đã được tạo thành công
                var categories = await _categoryService.GetAllCategoriesAsync();
                var newCategory = categories.Categories?.FirstOrDefault(c => 
                    c.Name.Equals(CategoryViewModel.Name, StringComparison.OrdinalIgnoreCase));
                    
                if (newCategory != null)
                {
                    // Danh mục đã được tạo thành công mặc dù API trả về lỗi
                    SuccessMessage = "Tạo danh mục mới thành công";
                    return RedirectToPage("./Index");
                }
                
                // Xử lý lỗi từ API
                string errorMsg = result?.Message ?? "Có lỗi xảy ra khi tạo danh mục";
                
                // Kiểm tra nếu là lỗi "Tên danh mục đã tồn tại"
                if (errorMsg.Contains("đã tồn tại"))
                {
                    ModelState.AddModelError("CategoryViewModel.Name", "Tên danh mục này đã tồn tại, vui lòng chọn tên khác");
                }
                else
                {
                    ModelState.AddModelError("", errorMsg);
                }
                
                // Ghi log lỗi
                Console.WriteLine($"API Error: {errorMsg}");
                
                return Page();
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ
                ModelState.AddModelError("", $"Lỗi khi tạo danh mục: {ex.Message}");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Page();
            }
        }
    }
} 