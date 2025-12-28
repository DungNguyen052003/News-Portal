using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Tags
{
    public class EditModel : PageModel
    {
        private readonly TagService _tagService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EditModel(TagService tagService, IHttpContextAccessor httpContextAccessor)
        {
            _tagService = tagService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public TagUpdateViewModel TagViewModel { get; set; } = new TagUpdateViewModel();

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
                var tag = await _tagService.GetTagByIdAsync(id);
                if (tag == null)
                {
                    return NotFound();
                }

                TagViewModel = new TagUpdateViewModel
                {
                    TagId = tag.TagId,
                    Name = tag.Name
                };

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải thông tin thẻ: {ex.Message}";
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
                var result = await _tagService.UpdateTagAsync(TagViewModel);
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Cập nhật thẻ thành công";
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
                ErrorMessage = $"Lỗi khi cập nhật thẻ: {ex.Message}";
                return Page();
            }
        }
    }
} 