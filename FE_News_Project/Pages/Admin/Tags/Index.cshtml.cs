using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Tags
{
    public class IndexModel : PageModel
    {
        private readonly TagService _tagService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(TagService tagService, IHttpContextAccessor httpContextAccessor)
        {
            _tagService = tagService;
            _httpContextAccessor = httpContextAccessor;
        }

        public TagListViewModel TagList { get; set; } = new TagListViewModel();
        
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
                TagList = await _tagService.GetAllTagsAsync();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải danh sách thẻ: {ex.Message}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                var result = await _tagService.DeleteTagAsync(id);
                if (result != null && result.IsSuccess)
                {
                    SuccessMessage = "Xóa thẻ thành công";
                }
                else
                {
                    ErrorMessage = result?.Message ?? "Có lỗi xảy ra khi xóa thẻ";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi xóa thẻ: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
} 