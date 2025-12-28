using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FE_News_Project.Pages.Admin.Tags
{
    public class CreateModel : PageModel
    {
        private readonly TagService _tagService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateModel(TagService tagService, IHttpContextAccessor httpContextAccessor)
        {
            _tagService = tagService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty]
        public TagCreateViewModel TagViewModel { get; set; } = new TagCreateViewModel();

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
                // Ghi log thông tin thẻ trước khi gửi đến API
                Console.WriteLine($"Sending tag to API: Name={TagViewModel.Name}");
                
                var result = await _tagService.CreateTagAsync(TagViewModel);
                
                // Ghi log kết quả API
                Console.WriteLine($"API result: IsSuccess={result?.IsSuccess}, Message={result?.Message}");
                
                // Nếu API trả về thành công hoặc thẻ đã được tạo (kiểm tra trong TagService)
                if (result != null && result.IsSuccess)
                {
                    SuccessMessage = "Tạo thẻ mới thành công";
                    return RedirectToPage("./Index");
                }
                
                // Kiểm tra thêm xem thẻ có thể đã được tạo thành công
                var tags = await _tagService.GetAllTagsAsync();
                var newTag = tags.Tags?.FirstOrDefault(t => 
                    t.Name.Equals(TagViewModel.Name, StringComparison.OrdinalIgnoreCase));
                    
                if (newTag != null)
                {
                    // Thẻ đã được tạo thành công mặc dù API trả về lỗi
                    SuccessMessage = "Tạo thẻ mới thành công";
                    return RedirectToPage("./Index");
                }
                
                // Xử lý lỗi từ API
                string errorMsg = result?.Message ?? "Có lỗi xảy ra khi tạo thẻ";
                
                // Kiểm tra nếu là lỗi "Tên thẻ đã tồn tại"
                if (errorMsg.Contains("đã tồn tại"))
                {
                    ModelState.AddModelError("TagViewModel.Name", "Tên thẻ này đã tồn tại, vui lòng chọn tên khác");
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
                ModelState.AddModelError("", $"Lỗi khi tạo thẻ: {ex.Message}");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Page();
            }
        }
    }
} 