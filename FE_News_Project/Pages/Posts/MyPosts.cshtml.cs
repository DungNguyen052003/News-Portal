using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Posts
{
    public class MyPostsModel : PageModel
    {
        private readonly PostService _postService;
        private readonly AuthService _authService;

        public PaginatedResultViewModel<PostViewModel> Posts { get; set; } = new PaginatedResultViewModel<PostViewModel>();
        public PostFilterViewModel Filter { get; set; } = new PostFilterViewModel();

        public MyPostsModel(PostService postService, AuthService authService)
        {
            _postService = postService;
            _authService = authService;
        }

        public async Task<IActionResult> OnGetAsync(string? searchTerm = null, string? categoryId = null, List<string>? tagIds = null,
            DateTime? fromDate = null, DateTime? toDate = null, int page = 1, int pageSize = 10)
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để xem bài viết của mình.";
                return RedirectToPage("/Account/Login", new { returnUrl = "/Posts/MyPosts" });
            }

            // Check if user has permission to create posts (Writer, Manager, Admin)
            // Reader không có quyền tạo bài nên cũng không có "bài viết của tôi"
            if (!_authService.CanCreatePost())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập trang này. Chỉ Writer, Manager và Admin mới có thể quản lý bài viết.";
                return RedirectToPage("/Index");
            }

            Filter = new PostFilterViewModel
            {
                SearchTerm = searchTerm,
                CategoryIdString = categoryId,
                TagIds = tagIds,
                FromDate = fromDate,
                ToDate = toDate,
                Page = page > 0 ? page : 1,
                PageSize = pageSize > 0 ? pageSize : 10
            };

            // Chuyển đổi categoryId từ string sang int nếu có
            if (!string.IsNullOrEmpty(categoryId) && int.TryParse(categoryId, out int catId))
            {
                Filter.CategoryId = catId;
            }

            // Get current user ID
            var userId = _authService.GetUserId();
            Filter.AuthorId = userId; // Thêm lọc theo người dùng hiện tại
            
            // For now, we'll just use the regular GetPosts method since the API doesn't have a specific endpoint for user posts
            var result = await _postService.GetPostsAsync(Filter);
            if (result != null)
            {
                Posts = result;
                
                // Đảm bảo các thuộc tính tương thích với code cũ
                Posts.CurrentPage = Posts.PageIndex;
                Posts.PageCount = Posts.TotalPages;
                Posts.TotalCount = Posts.TotalItems;
                
                // Đảm bảo mỗi post đều có Id và ImageUrls
                foreach (var post in Posts.Items)
                {
                    if (string.IsNullOrEmpty(post.Id))
                    {
                        post.Id = post.PostId.ToString();
                    }
                    
                    if (post.ImageUrls == null)
                    {
                        post.ImageUrls = new List<string>();
                        
                        // Nếu có Images, chuyển đổi sang ImageUrls
                        if (post.Images != null && post.Images.Any())
                        {
                            post.ImageUrls = post.Images.Select(img => img.ImageUrl).ToList();
                        }
                        // Nếu có DefaultImage, thêm vào ImageUrls
                        else if (post.DefaultImage != null)
                        {
                            post.ImageUrls.Add(post.DefaultImage.ImageUrl);
                        }
                    }
                }
            }

            return Page();
        }
    }
} 