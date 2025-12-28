using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AuthService _authService;

        [BindProperty]
        public RegisterViewModel Input { get; set; } = new RegisterViewModel();

        public string? ErrorMessage { get; set; }

        public RegisterModel(AuthService authService)
        {
            _authService = authService;
        }

        public IActionResult OnGet()
        {
            if (_authService.IsAuthenticated())
            {
                return RedirectToPage("/Index");
            }

            ViewData["ShowSidebar"] = false;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ViewData["ShowSidebar"] = false;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await _authService.RegisterAsync(Input);

            if (result == null || !result.IsSuccess)
            {
                ErrorMessage = result?.Message ?? "Đăng ký không thành công. Vui lòng thử lại.";
                return Page();
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToPage("./Login");
        }
    }
} 