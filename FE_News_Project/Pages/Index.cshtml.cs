using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PostService _postService;

        public List<Models.PostViewModel> Posts { get; set; } = new List<Models.PostViewModel>();
        public PostFilterViewModel Filter { get; set; } = new PostFilterViewModel();

        public IndexModel(PostService postService)
        {
            _postService = postService;
        }

        public async Task OnGetAsync(string? searchTerm = null, string? categoryId = null, List<string>? tagIds = null, 
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            Filter = new PostFilterViewModel
            {
                SearchTerm = searchTerm,
                CategoryIdString = categoryId,
                TagIds = tagIds,
                FromDate = fromDate,
                ToDate = toDate
            };

            // Chuyển đổi categoryId từ string sang int nếu có
            if (!string.IsNullOrEmpty(categoryId) && int.TryParse(categoryId, out int catId))
            {
                Filter.CategoryId = catId;
            }

            var result = await _postService.GetAllPostsAsync(Filter);
            if (result != null)
            {
                Posts = result;

                // Đảm bảo mỗi post đều có ImageUrls để tránh lỗi
                foreach (var post in Posts)
                {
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

                    // Đảm bảo Id được gán giá trị từ PostId
                    if (string.IsNullOrEmpty(post.Id))
                    {
                        post.Id = post.PostId.ToString();
                    }
                }
            }
        }
    }
} 