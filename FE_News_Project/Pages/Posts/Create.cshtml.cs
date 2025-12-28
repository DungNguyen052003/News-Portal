using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Posts
{
    public class CreateModel : PageModel
    {
        private readonly PostService _postService;
        private readonly AuthService _authService;
        private readonly IWebHostEnvironment _environment;

        [BindProperty]
        public CreatePostViewModel Input { get; set; } = new CreatePostViewModel();

        public CreateModel(PostService postService, AuthService authService, IWebHostEnvironment environment)
        {
            _postService = postService;
            _authService = authService;
            _environment = environment;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để đăng bài viết.";
                return RedirectToPage("/Account/Login", new { returnUrl = "/Posts/Create" });
            }

            // Check if user has permission to create posts (Writer, Manager, Admin)
            if (!_authService.CanCreatePost())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền đăng bài viết. Chỉ Writer, Manager và Admin mới có thể đăng bài.";
                return RedirectToPage("/Index");
            }

            // Prepare view model
            var viewModel = await _postService.PrepareCreatePostViewModelAsync();
            Input = CreatePostViewModel.FromPostCreateViewModel(viewModel);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để đăng bài viết.";
                return RedirectToPage("/Account/Login", new { returnUrl = "/Posts/Create" });
            }

            // Check if user has permission to create posts (Writer, Manager, Admin)
            if (!_authService.CanCreatePost())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền đăng bài viết. Chỉ Writer, Manager và Admin mới có thể đăng bài.";
                return RedirectToPage("/Index");
            }

            if (!ModelState.IsValid)
            {
                // Reload categories and tags if model is invalid
                var reloadedViewModel = await _postService.PrepareCreatePostViewModelAsync();
                var model = CreatePostViewModel.FromPostCreateViewModel(reloadedViewModel);
                Input.AvailableCategories = model.AvailableCategories;
                Input.AvailableTags = model.AvailableTags;
                return Page();
            }

            // Create post
            var postCreateViewModel = Input.ToPostCreateViewModel();
            var apiResponse = await _postService.CreatePostAsync(postCreateViewModel, _environment.WebRootPath);
            if (apiResponse != null && apiResponse.IsSuccess)
            {
                TempData["SuccessMessage"] = "Bài viết đã được đăng thành công!";
                return RedirectToPage("/Index");
            }
            else
            {
                string errorMessage = apiResponse != null && !string.IsNullOrEmpty(apiResponse.Message) 
                    ? apiResponse.Message 
                    : "Đã xảy ra lỗi khi đăng bài viết. Vui lòng thử lại sau.";
                ModelState.AddModelError(string.Empty, errorMessage);
                
                // Reload categories and tags
                var reloadViewModel = await _postService.PrepareCreatePostViewModelAsync();
                var model = CreatePostViewModel.FromPostCreateViewModel(reloadViewModel);
                Input.AvailableCategories = model.AvailableCategories;
                Input.AvailableTags = model.AvailableTags;
                
                return Page();
            }
        }
    }
} 