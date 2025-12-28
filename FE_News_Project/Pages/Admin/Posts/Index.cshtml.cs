using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Admin.Posts
{
    public class IndexModel : PageModel
    {
        private readonly PostService _postService;
        private readonly AuthService _authService;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public PostListViewModel PostList { get; set; } = new PostListViewModel();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Status { get; set; } = string.Empty; // All, Published, Draft

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public IndexModel(PostService postService, AuthService authService)
        {
            _postService = postService;
            _authService = authService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is authenticated and has Manager role
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để truy cập trang này.";
                return RedirectToPage("/Account/Login", new { returnUrl = "/Admin/Posts" });
            }

            if (!_authService.IsInRole("Manager") && !_authService.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập trang này. Chỉ Manager và Admin mới có thể quản lý bài viết.";
                return RedirectToPage("/Index");
            }

            try
            {
                // Set success/error messages from TempData
                if (TempData["SuccessMessage"] != null)
                    SuccessMessage = TempData["SuccessMessage"].ToString() ?? string.Empty;

                if (TempData["ErrorMessage"] != null)
                    ErrorMessage = TempData["ErrorMessage"].ToString() ?? string.Empty;

                // Prepare filter
                var filter = new PostFilterModel
                {
                    SearchTerm = SearchTerm,
                    CategoryId = CategoryId,
                    Page = PageNumber,
                    PageSize = 10
                };

                // Set publish status filter
                if (Status == "Published")
                    filter.IsPublished = true;
                else if (Status == "Draft")
                    filter.IsPublished = false;
                // If Status == "All" or empty, don't filter by IsPublished

                PostList = await _postService.GetPostsAsync(filter);

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Đã xảy ra lỗi: {ex.Message}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostTogglePublishAsync(int postId)
        {
            // Check if user is authenticated and has Manager role
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để thực hiện thao tác này.";
                return RedirectToPage("/Account/Login");
            }

            if (!_authService.IsInRole("Manager") && !_authService.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện thao tác này.";
                return RedirectToPage();
            }

            try
            {
                var result = await _postService.TogglePostPublishStatusAsync(postId);
                if (result != null && result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Trạng thái bài viết đã được cập nhật thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = result?.Message ?? "Đã xảy ra lỗi khi cập nhật trạng thái bài viết.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Đã xảy ra lỗi: {ex.Message}";
            }

            // Redirect to preserve query parameters
            var redirectUrl = $"/Admin/Posts?SearchTerm={SearchTerm}&CategoryId={CategoryId}&Status={Status}&PageNumber={PageNumber}";
            return Redirect(redirectUrl);
        }

        public async Task<IActionResult> OnPostDeleteAsync(int postId)
        {
            // Check if user is authenticated and has Manager role
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để thực hiện thao tác này.";
                return RedirectToPage("/Account/Login");
            }

            if (!_authService.IsInRole("Manager") && !_authService.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện thao tác này.";
                return RedirectToPage();
            }

            try
            {
                var result = await _postService.DeletePostAsync(postId);
                if (result != null && result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Bài viết đã được xóa thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = result?.Message ?? "Đã xảy ra lỗi khi xóa bài viết.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Đã xảy ra lỗi: {ex.Message}";
            }

            // Redirect to preserve query parameters
            var redirectUrl = $"/Admin/Posts?SearchTerm={SearchTerm}&CategoryId={CategoryId}&Status={Status}&PageNumber={PageNumber}";
            return Redirect(redirectUrl);
        }
    }
}
