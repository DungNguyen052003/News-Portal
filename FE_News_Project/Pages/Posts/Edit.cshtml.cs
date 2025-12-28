using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Posts
{
    public class EditModel : PageModel
    {
        private readonly PostService _postService;
        private readonly AuthService _authService;
        private readonly IWebHostEnvironment _environment;

        [BindProperty]
        public EditPostViewModel Input { get; set; } = new EditPostViewModel();

        public EditModel(PostService postService, AuthService authService, IWebHostEnvironment environment)
        {
            _postService = postService;
            _authService = authService;
            _environment = environment;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để chỉnh sửa bài viết.";
                return RedirectToPage("/Account/Login", new { returnUrl = $"/Posts/Edit?id={id}" });
            }

            // Check if user has permission to create posts (Writer, Manager, Admin)
            if (!_authService.CanCreatePost())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa bài viết. Chỉ Writer, Manager và Admin mới có thể tạo/sửa bài.";
                return RedirectToPage("/Index");
            }

            try
            {
                // Check if current user is author or admin
                var currentUserId = _authService.GetCurrentUserId();
                var post = await _postService.GetPostByIdAsync(id);
                
                if (post == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy bài viết.";
                    return RedirectToPage("/Index");
                }
                
                if (post.AuthorId != currentUserId && !_authService.IsInRole("Admin") && !_authService.IsInRole("Manager"))
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa bài viết này.";
                    return RedirectToPage("/Posts/Details", new { id });
                }

                // Prepare view model
                var viewModel = await _postService.PrepareUpdatePostViewModelAsync(id);
                Input = EditPostViewModel.FromPostUpdateViewModel(viewModel);
                
                // Ensure AvailableCategories and AvailableTags are populated
                Input.AvailableCategories = viewModel.AvailableCategories;
                Input.AvailableTags = viewModel.AvailableTags;
                
                return Page();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Đã xảy ra lỗi: {ex.Message}";
                return RedirectToPage("/Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để chỉnh sửa bài viết.";
                return RedirectToPage("/Account/Login", new { returnUrl = $"/Posts/Edit/{Input.PostId}" });
            }

            // Check if user has permission to create posts (Writer, Manager, Admin)
            if (!_authService.CanCreatePost())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền chỉnh sửa bài viết. Chỉ Writer, Manager và Admin mới có thể tạo/sửa bài.";
                return RedirectToPage("/Index");
            }

            if (!ModelState.IsValid)
            {
                // Reload categories and tags if model is invalid
                var reloadedViewModel = await _postService.PrepareUpdatePostViewModelAsync(Input.PostId);
                var model = EditPostViewModel.FromPostUpdateViewModel(reloadedViewModel);
                Input.AvailableCategories = model.AvailableCategories;
                Input.AvailableTags = model.AvailableTags;
                Input.ExistingImages = model.ExistingImages;
                return Page();
            }

            // Update post
            var postUpdateViewModel = Input.ToPostUpdateViewModel();
            var apiResponse = await _postService.UpdatePostAsync(postUpdateViewModel, _environment.WebRootPath);
            if (apiResponse != null && apiResponse.IsSuccess)
            {
                TempData["SuccessMessage"] = "Bài viết đã được cập nhật thành công!";
                return RedirectToPage("/Posts/Details", new { id = Input.PostId });
            }
            else
            {
                string errorMessage = apiResponse != null && !string.IsNullOrEmpty(apiResponse.Message)
                    ? apiResponse.Message 
                    : "Đã xảy ra lỗi khi cập nhật bài viết. Vui lòng thử lại sau.";
                ModelState.AddModelError(string.Empty, errorMessage);
                
                // Reload categories and tags
                var reloadViewModel = await _postService.PrepareUpdatePostViewModelAsync(Input.PostId);
                var model = EditPostViewModel.FromPostUpdateViewModel(reloadViewModel);
                Input.AvailableCategories = model.AvailableCategories;
                Input.AvailableTags = model.AvailableTags;
                Input.ExistingImages = model.ExistingImages;
                
                return Page();
            }
        }
    }
} 