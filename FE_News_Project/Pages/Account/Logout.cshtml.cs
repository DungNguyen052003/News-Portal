using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly AuthService _authService;

        public LogoutModel(AuthService authService)
        {
            _authService = authService;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPostLogout()
        {
            _authService.Logout();
            return RedirectToPage("/Index");
        }
    }
} 