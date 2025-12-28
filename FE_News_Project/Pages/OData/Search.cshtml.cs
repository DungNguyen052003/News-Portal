using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.OData
{
    public class SearchModel : PageModel
    {
        private readonly PostService _postService;
        private readonly CategoryService _categoryService;
        private readonly TagService _tagService;

        public SearchModel(PostService postService, CategoryService categoryService, TagService tagService)
        {
            _postService = postService;
            _categoryService = categoryService;
            _tagService = tagService;
        }

        public List<PostViewModel> Posts { get; set; } = new List<PostViewModel>();
        public List<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
        public List<TagViewModel> Tags { get; set; } = new List<TagViewModel>();
        public PostFilterViewModel SearchQuery { get; set; } = new PostFilterViewModel();
        public string? CategoryName { get; set; }
        public int TotalItems { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);

        public async Task<IActionResult> OnGetAsync(
            string? searchTerm = null, 
            string? categoryId = null, 
            string[]? tagIds = null,
            string? fromDate = null, 
            string? toDate = null,
            string? orderBy = "newest",
            int page = 1)
        {
            try
            {
                // Debug logging
                Console.WriteLine($"=== OData Search Handler ===");
                Console.WriteLine($"Search OnGet called with:");
                Console.WriteLine($"  searchTerm={searchTerm}");
                Console.WriteLine($"  categoryId={categoryId}");
                Console.WriteLine($"  tagIds={string.Join(",", tagIds ?? new string[0])}");
                Console.WriteLine($"  fromDate={fromDate}");
                Console.WriteLine($"  toDate={toDate}");
                Console.WriteLine($"  orderBy={orderBy}");
                Console.WriteLine($"  page={page}");

                // Khởi tạo filter
                SearchQuery = new PostFilterViewModel
                {
                    SearchTerm = searchTerm,
                    CategoryIdString = categoryId,
                    TagIds = tagIds?.ToList(),
                    OrderBy = orderBy ?? "newest",
                    Page = page,
                    PageSize = PageSize
                };

            // Lưu lại trang hiện tại
            CurrentPage = page;

            // Chuyển đổi categoryId từ string sang int nếu có
            if (!string.IsNullOrEmpty(categoryId) && int.TryParse(categoryId, out int catId))
            {
                SearchQuery.CategoryId = catId;
            }

            // Xử lý ngày tháng
            if (!string.IsNullOrEmpty(fromDate) && DateTime.TryParse(fromDate, out DateTime from))
            {
                SearchQuery.FromDate = from;
            }

            if (!string.IsNullOrEmpty(toDate) && DateTime.TryParse(toDate, out DateTime to))
            {
                SearchQuery.ToDate = to;
            }

            // Tải danh mục và thẻ
            var categoriesResponse = await _categoryService.GetAllCategoriesAsync();
            Categories = categoriesResponse?.Categories?.Select(c => new CategoryViewModel 
            { 
                CategoryId = c.CategoryId, 
                Name = c.Name,
                Id = c.CategoryId.ToString()
            }).ToList() ?? new List<CategoryViewModel>();
            
            var tagsResponse = await _tagService.GetAllTagsAsync();
            Tags = tagsResponse?.Tags?.Select(t => new TagViewModel 
            { 
                TagId = t.TagId, 
                Name = t.Name,
                Id = t.TagId.ToString()
            }).ToList() ?? new List<TagViewModel>();

            // Lấy tên danh mục nếu có
            if (SearchQuery.CategoryId.HasValue)
            {
                var category = Categories.FirstOrDefault(c => c.CategoryId == SearchQuery.CategoryId.Value);
                if (category != null)
                {
                    CategoryName = category.Name;
                }
            }

            // Gọi service để tìm kiếm với OData
            Console.WriteLine("Calling GetPostsWithODataAsync...");
            var allPosts = await _postService.GetPostsWithODataAsync(SearchQuery);
            Console.WriteLine($"Got {allPosts.Count} posts from search");
            
            // Lưu tổng số bài viết
            TotalItems = allPosts.Count;
            
            // Phân trang thủ công (vì OData không hỗ trợ phân trang)
            Posts = allPosts
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            Console.WriteLine($"Displaying {Posts.Count} posts on page {CurrentPage}");
            return Page();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Search OnGetAsync: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            
            // Khởi tạo giá trị mặc định
            Posts = new List<PostViewModel>();
            Categories = new List<CategoryViewModel>();
            Tags = new List<TagViewModel>();
            TotalItems = 0;
            
            return Page();
        }
        }

        public string GetOrderByText()
        {
            return SearchQuery.OrderBy switch
            {
                "newest" => "Mới nhất",
                "oldest" => "Cũ nhất",
                "title" => "Tiêu đề (A-Z)",
                _ => "Mới nhất"
            };
        }
        
        public string GetPageUrl(int pageNumber)
        {
            var queryParams = new List<string>();
            
            if (!string.IsNullOrEmpty(SearchQuery.SearchTerm))
                queryParams.Add($"searchTerm={Uri.EscapeDataString(SearchQuery.SearchTerm)}");
                
            if (SearchQuery.CategoryId.HasValue)
                queryParams.Add($"categoryId={SearchQuery.CategoryId.Value}");
                
            if (SearchQuery.TagIds != null && SearchQuery.TagIds.Any())
                foreach (var tagId in SearchQuery.TagIds)
                    queryParams.Add($"tagIds={Uri.EscapeDataString(tagId)}");
                
            if (SearchQuery.FromDate.HasValue)
                queryParams.Add($"fromDate={SearchQuery.FromDate.Value:yyyy-MM-dd}");
                
            if (SearchQuery.ToDate.HasValue)
                queryParams.Add($"toDate={SearchQuery.ToDate.Value:yyyy-MM-dd}");
                
            if (!string.IsNullOrEmpty(SearchQuery.OrderBy))
                queryParams.Add($"orderBy={SearchQuery.OrderBy}");
                
            queryParams.Add($"page={pageNumber}");
            
            return $"/OData/Search?{string.Join("&", queryParams)}";
        }
    }
} 