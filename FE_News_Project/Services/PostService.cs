using FE_News_Project.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Web;

namespace FE_News_Project.Services
{
    public class PostService
    {
        private readonly ApiService _apiService;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl = "api/posts";
        private readonly HttpClient _httpClient;

        public PostService(ApiService apiService, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _apiService = apiService;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient("APIClient");
        }

        public async Task<PostListViewModel> GetPostsAsync(PostFilterModel filter)
        {
            Console.WriteLine($"=== GetPostsAsync called ===");
            Console.WriteLine($"SearchTerm: {filter.SearchTerm}");
            Console.WriteLine($"CategoryId: {filter.CategoryId}");
            Console.WriteLine($"AuthorId: {filter.AuthorId}");
            Console.WriteLine($"IsPublished: {filter.IsPublished}");
            Console.WriteLine($"Page: {filter.Page}");
            Console.WriteLine($"PageSize: {filter.PageSize}");

            var queryParams = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(filter.SearchTerm))
                queryParams.Add("searchTerm", filter.SearchTerm);

            if (filter.CategoryId.HasValue)
                queryParams.Add("categoryId", filter.CategoryId.Value.ToString());

            if (!string.IsNullOrEmpty(filter.AuthorId))
                queryParams.Add("authorId", filter.AuthorId);

            if (filter.IsPublished.HasValue)
                queryParams.Add("isPublished", filter.IsPublished.Value.ToString().ToLower());

            queryParams.Add("page", filter.Page.ToString());
            queryParams.Add("pageSize", filter.PageSize.ToString());

            var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={HttpUtility.UrlEncode(kvp.Value)}"));
            var url = string.IsNullOrEmpty(queryString) ? _baseUrl : $"{_baseUrl}?{queryString}";

            Console.WriteLine($"Final API URL: {url}");

            var response = await _apiService.GetAsync<PaginatedResultViewModel<PostViewModel>>(url);
            
            Console.WriteLine($"API Response received: {response != null}");
            Console.WriteLine($"Items count: {response?.Items?.Count ?? 0}");
            
            if (response?.Items != null)
            {
                // Đảm bảo tất cả post có thuộc tính Id được set
                foreach (var post in response.Items)
                {
                    if (string.IsNullOrEmpty(post.Id))
                        post.Id = post.PostId.ToString();
                }
                
                Console.WriteLine($"Returning {response.Items.Count} posts");
                
                return new PostListViewModel
                {
                    Posts = response.Items,
                    TotalItems = response.TotalItems,
                    TotalPages = response.TotalPages,
                    CurrentPage = response.PageIndex,
                    PageSize = response.PageSize
                };
            }

            Console.WriteLine("No response or items, returning empty result");
            return new PostListViewModel();
        }

        public async Task<PaginatedResultViewModel<PostViewModel>> GetPostsAsync(PostFilterViewModel filter)
        {
            var queryParams = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(filter.SearchTerm))
                queryParams.Add("searchTerm", filter.SearchTerm);

            if (filter.CategoryId.HasValue)
                queryParams.Add("categoryId", filter.CategoryId.Value.ToString());
            else if (!string.IsNullOrEmpty(filter.CategoryIdString))
                queryParams.Add("categoryId", filter.CategoryIdString);

            if (filter.TagId.HasValue)
                queryParams.Add("tagId", filter.TagId.Value.ToString());

            if (filter.TagIds != null && filter.TagIds.Any())
            {
                for (int i = 0; i < filter.TagIds.Count; i++)
                {
                    queryParams.Add($"tagIds[{i}]", filter.TagIds[i]);
                }
            }

            if (!string.IsNullOrEmpty(filter.AuthorId))
                queryParams.Add("authorId", filter.AuthorId);

            if (filter.IsPublished.HasValue)
                queryParams.Add("isPublished", filter.IsPublished.Value.ToString().ToLower());

            if (filter.FromDate.HasValue)
                queryParams.Add("fromDate", filter.FromDate.Value.ToString("yyyy-MM-dd"));

            if (filter.ToDate.HasValue)
                queryParams.Add("toDate", filter.ToDate.Value.ToString("yyyy-MM-dd"));

            // Chuyển đổi OrderBy thành SortBy và SortDesc
            string sortBy = "CreatedAt";
            bool sortDesc = true;
            
            switch (filter.OrderBy)
            {
                case "newest":
                    sortBy = "CreatedAt";
                    sortDesc = true;
                    break;
                case "oldest":
                    sortBy = "CreatedAt";
                    sortDesc = false;
                    break;
                case "title":
                    sortBy = "Title";
                    sortDesc = false;
                    break;
            }
            
            queryParams.Add("sortBy", sortBy);
            queryParams.Add("sortDesc", sortDesc.ToString().ToLower());

            queryParams.Add("page", filter.Page.ToString());
            queryParams.Add("pageSize", filter.PageSize.ToString());

            var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={HttpUtility.UrlEncode(kvp.Value)}"));
            var url = string.IsNullOrEmpty(queryString) ? _baseUrl : $"{_baseUrl}?{queryString}";

            var response = await _apiService.GetAsync<PaginatedResultViewModel<PostViewModel>>(url);
            
            if (response?.Items != null)
            {
                // Đảm bảo tất cả post có thuộc tính Id được set
                foreach (var post in response.Items)
                {
                    if (string.IsNullOrEmpty(post.Id))
                        post.Id = post.PostId.ToString();
                    
                    // Xử lý DefaultImageUrl
                    if (post.DefaultImage != null)
                    {
                        post.DefaultImageUrl = post.DefaultImage.ImageUrl;
                    }
                    else if (post.Images != null && post.Images.Any())
                    {
                        post.DefaultImageUrl = post.Images.FirstOrDefault()?.ImageUrl;
                    }
                }
            }
            
            return response ?? new PaginatedResultViewModel<PostViewModel>();
        }

        public async Task<List<PostViewModel>> GetAllPostsAsync(PostFilterViewModel filter = null)
        {
            try
            {
                Console.WriteLine($"=== GetAllPostsAsync called ===");
                Console.WriteLine($"Filter provided: {filter != null}");
                
                if (filter != null)
                {
                    Console.WriteLine($"SearchTerm: {filter.SearchTerm}");
                    Console.WriteLine($"CategoryId: {filter.CategoryId}");
                    Console.WriteLine($"CategoryIdString: {filter.CategoryIdString}");
                    Console.WriteLine($"TagIds: {string.Join(",", filter.TagIds ?? new List<string>())}");
                    Console.WriteLine($"FromDate: {filter.FromDate}");
                    Console.WriteLine($"ToDate: {filter.ToDate}");
                    Console.WriteLine($"OrderBy: {filter.OrderBy}");
                }
                
                string apiUrl = _baseUrl;
                var queryParams = new List<string>();
                
                // Thêm các tham số filter nếu có
                if (filter != null)
                {
                    if (!string.IsNullOrEmpty(filter.SearchTerm))
                        queryParams.Add($"searchTerm={HttpUtility.UrlEncode(filter.SearchTerm)}");
                    
                    if (filter.CategoryId.HasValue)
                        queryParams.Add($"categoryId={filter.CategoryId.Value}");
                    else if (!string.IsNullOrEmpty(filter.CategoryIdString))
                        queryParams.Add($"categoryId={filter.CategoryIdString}");
                    
                    if (filter.TagIds != null && filter.TagIds.Any())
                    {
                        foreach (var tagId in filter.TagIds)
                        {
                            queryParams.Add($"tagIds={tagId}");
                        }
                    }
                    
                    if (filter.FromDate.HasValue)
                        queryParams.Add($"fromDate={filter.FromDate.Value:yyyy-MM-dd}");
                    
                    if (filter.ToDate.HasValue)
                        queryParams.Add($"toDate={filter.ToDate.Value:yyyy-MM-dd}");
                    
                    // Mặc định sắp xếp theo mới nhất
                    queryParams.Add("sortBy=CreatedAt");
                    queryParams.Add("sortDesc=true");
                    
                    // Chỉ lấy các bài viết đã được publish
                    queryParams.Add("isPublished=true");
                    
                    // Lấy nhiều posts để hiển thị
                    queryParams.Add("page=1");
                    queryParams.Add("pageSize=100");
                }
                else
                {
                    // Nếu không có filter, vẫn chỉ lấy post đã publish
                    queryParams.Add("isPublished=true");
                    queryParams.Add("sortBy=CreatedAt");
                    queryParams.Add("sortDesc=true");
                    queryParams.Add("page=1");
                    queryParams.Add("pageSize=100");
                }
                
                // Kết hợp URL với parameters
                if (queryParams.Any())
                {
                    apiUrl += "?" + string.Join("&", queryParams);
                }
                else
                {
                    apiUrl += "/all";
                }
                
                Console.WriteLine($"Final API URL: {apiUrl}");
                
                // Gọi API
                var response = await _apiService.GetAsync<PaginatedResultViewModel<PostViewModel>>(apiUrl);
                List<PostViewModel> posts = null;
                
                if (response?.Items != null)
                {
                    posts = response.Items;
                    Console.WriteLine($"Received paginated response with {posts.Count} posts");
                }
                else
                {
                    // Fallback: thử gọi trực tiếp như List
                    posts = await _apiService.GetAsync<List<PostViewModel>>(apiUrl);
                    Console.WriteLine($"Received direct list response with {posts?.Count ?? 0} posts");
                }
                
                // Nếu không có kết quả, trả về danh sách rỗng
                if (posts == null)
                {
                    Console.WriteLine("No posts received, returning empty list");
                    return new List<PostViewModel>();
                }
                
                // Đảm bảo mỗi post đều có Id và ImageUrls
                foreach (var post in posts)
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
                
                return posts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllPostsAsync: {ex.Message}");
                return new List<PostViewModel>();
            }
        }

        public async Task<PostViewModel?> GetPostByIdAsync(int id)
        {
            return await _apiService.GetAsync<PostViewModel>($"{_baseUrl}/{id}");
        }

        public async Task<List<CategoryViewModel>?> GetCategoriesAsync()
        {
            return await _apiService.GetAsync<List<CategoryViewModel>>("api/categories");
        }

        public async Task<List<TagViewModel>?> GetTagsAsync()
        {
            return await _apiService.GetAsync<List<TagViewModel>>("api/tags");
        }

        public async Task<List<PostImageViewModel>?> GetPostImagesAsync(int postId)
        {
            return await _apiService.GetAsync<List<PostImageViewModel>>($"{_baseUrl}/{postId}/images");
        }

        public async Task<PostImageViewModel?> GetPostDefaultImageAsync(int postId)
        {
            return await _apiService.GetAsync<PostImageViewModel>($"{_baseUrl}/{postId}/defaultImage");
        }

        public async Task<PostCreateViewModel> PrepareCreatePostViewModelAsync()
        {
            var model = new PostCreateViewModel();
            
            // Load categories for dropdown
            var categories = await GetCategoriesAsync() ?? new List<CategoryViewModel>();
            model.AvailableCategories = categories;
            model.CategoryId = categories.FirstOrDefault()?.CategoryId ?? 0;

            // Load tags for multiselect
            var tags = await GetTagsAsync() ?? new List<TagViewModel>();
            model.AvailableTags = tags;
            model.TagIds = new List<int>();

            return model;
        }

        public async Task<PostUpdateViewModel> PrepareUpdatePostViewModelAsync(int postId)
        {
            var post = await GetPostByIdAsync(postId);
            if (post == null)
            {
                throw new KeyNotFoundException($"Post with ID {postId} not found");
            }

            // Load categories and tags
            var categories = await GetCategoriesAsync() ?? new List<CategoryViewModel>();
            var tags = await GetTagsAsync() ?? new List<TagViewModel>();

            var model = new PostUpdateViewModel
            {
                PostId = post.PostId,
                CategoryId = post.CategoryId,
                Title = post.Title,
                Content = post.Content,
                IsPublished = post.IsPublished,
                TagIds = post.Tags?.Select(t => t.TagId).ToList() ?? new List<int>(),
                ExistingImages = post.Images ?? new List<PostImageViewModel>(),
                DefaultImageId = post.DefaultImage?.PostImageId ?? 0,
                AvailableCategories = categories,
                AvailableTags = tags
            };

            return model;
        }

        public async Task<ApiResponse?> CreatePostAsync(PostCreateViewModel model, string webRootPath)
        {
            try
            {
                // Process images
                var images = new List<Dictionary<string, string>>();
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    for (int i = 0; i < model.ImageFiles.Count; i++)
                    {
                        var imageFile = model.ImageFiles[i];
                        if (imageFile.Length > 0)
                        {
                            // Save image to server
                            var imageUrl = await SaveImageAsync(imageFile, webRootPath);
                            
                            // Add to images list
                            images.Add(new Dictionary<string, string> { { "ImageUrl", imageUrl } });
                        }
                    }
                }

                // Create post DTO for API
                var postDto = new
                {
                    CategoryId = model.CategoryId,
                    Title = model.Title,
                    Content = model.Content,
                    IsPublished = model.IsPublished,
                    Images = images.Select(img => new { ImageUrl = img["ImageUrl"] }).ToList(),
                    DefaultImageIndex = model.DefaultImageIndex,
                    TagIds = model.TagIds
                };

                // Send to API
                return await _apiService.PostAsync<ApiResponse>(_baseUrl, postDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse?> UpdatePostAsync(PostUpdateViewModel model, string webRootPath)
        {
            try
            {
                var images = new List<object>();

                // Handle existing images
                if (model.ExistingImages != null)
                {
                    foreach (var image in model.ExistingImages)
                    {
                        if (model.ImagesToDelete == null || !model.ImagesToDelete.Contains(image.PostImageId))
                        {
                            images.Add(new
                            {
                                PostImageId = image.PostImageId,
                                ImageUrl = image.ImageUrl,
                                IsDelete = false
                            });
                        }
                        else
                        {
                            images.Add(new
                            {
                                PostImageId = image.PostImageId,
                                ImageUrl = image.ImageUrl,
                                IsDelete = true
                            });
                        }
                    }
                }

                // Handle new images
                if (model.NewImageFiles != null && model.NewImageFiles.Any())
                {
                    foreach (var imageFile in model.NewImageFiles)
                    {
                        if (imageFile.Length > 0)
                        {
                            // Save image to server
                            var imageUrl = await SaveImageAsync(imageFile, webRootPath);
                            
                            // Add to images list
                            images.Add(new
                            {
                                ImageUrl = imageUrl,
                                IsDelete = false
                            });
                        }
                    }
                }

                // Create post DTO for API
                var postDto = new
                {
                    PostId = model.PostId,
                    CategoryId = model.CategoryId,
                    Title = model.Title,
                    Content = model.Content,
                    IsPublished = model.IsPublished,
                    Images = images,
                    DefaultImageId = model.DefaultImageId,
                    TagIds = model.TagIds ?? new List<int>()
                };

                // Send to API
                return await _apiService.PutAsync<ApiResponse>(_baseUrl, postDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse?> DeletePostAsync(int postId)
        {
            return await _apiService.DeleteAsync<ApiResponse>($"{_baseUrl}/{postId}");
        }

        public async Task<ApiResponse?> TogglePostPublishStatusAsync(int postId)
        {
            return await _apiService.PatchAsync<ApiResponse>($"{_baseUrl}/TogglePublish/{postId}");
        }

        public async Task<ApiResponse?> AddPostImageAsync(int postId, IFormFile imageFile, string webRootPath)
        {
            try
            {
                // Save image to server
                var imageUrl = await SaveImageAsync(imageFile, webRootPath);
                
                // Send to API
                var imageDto = new { ImageUrl = imageUrl };
                return await _apiService.PostAsync<ApiResponse>($"{_baseUrl}/{postId}/images", imageDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse?> SetDefaultImageAsync(int postId, int imageId)
        {
            return await _apiService.PatchAsync<ApiResponse>($"{_baseUrl}/{postId}/images/{imageId}/setDefault");
        }

        public async Task<ApiResponse?> DeletePostImageAsync(int postId, int imageId)
        {
            return await _apiService.DeleteAsync<ApiResponse>($"{_baseUrl}/{postId}/images/{imageId}");
        }

        public async Task<List<PostViewModel>> GetPostsWithODataAsync(PostFilterViewModel filter)
        {
            try
            {
                Console.WriteLine($"GetPostsWithODataAsync called with filter: SearchTerm={filter.SearchTerm}, CategoryId={filter.CategoryId}, TagIds={string.Join(",", filter.TagIds ?? new List<string>())}, FromDate={filter.FromDate}, ToDate={filter.ToDate}, OrderBy={filter.OrderBy}");

                // Sử dụng endpoint OData
                var baseUrl = "api/posts/odata";
                var queryParams = new List<string>();

                // Thêm các tham số filter
                if (!string.IsNullOrEmpty(filter.SearchTerm))
                {
                    queryParams.Add($"SearchTerm={Uri.EscapeDataString(filter.SearchTerm)}");
                }

                if (filter.CategoryId.HasValue)
                {
                    queryParams.Add($"CategoryId={filter.CategoryId.Value}");
                }

                if (filter.FromDate.HasValue)
                {
                    queryParams.Add($"FromDate={filter.FromDate.Value:yyyy-MM-dd}");
                }

                if (filter.ToDate.HasValue)
                {
                    queryParams.Add($"ToDate={filter.ToDate.Value:yyyy-MM-dd}");
                }

                // Sắp xếp
                string orderBy = filter.OrderBy ?? "newest";
                queryParams.Add($"OrderBy={orderBy}");

                // Phân trang - lấy tất cả
                queryParams.Add("Page=1");
                queryParams.Add("PageSize=1000");
                
                // Kết hợp tất cả tham số
                var fullUrl = queryParams.Any() ? $"{baseUrl}?{string.Join("&", queryParams)}" : baseUrl;

                Console.WriteLine($"=== OData Search Frontend ===");
                Console.WriteLine($"Base URL: {baseUrl}");
                Console.WriteLine($"Query Params: {string.Join(", ", queryParams)}");
                Console.WriteLine($"Final URL: {fullUrl}");

                // Gọi API 
                var response = await _apiService.GetAsync<PagedResultDTO<PostViewModel>>(fullUrl);
                
                Console.WriteLine($"Response received: {response != null}");
                Console.WriteLine($"Response Items count: {response?.Items?.Count ?? 0}");
                
                if (response?.Items != null)
                {
                    var posts = response.Items.ToList();
                    Console.WriteLine($"Posts count before filtering: {posts.Count}");
                    
                    // Lọc thêm theo tags nếu cần (vì API không dễ dàng filter theo collection)
                    if (filter.TagIds != null && filter.TagIds.Any())
                    {
                        var tagIdsInt = filter.TagIds
                            .Where(id => int.TryParse(id, out _))
                            .Select(id => int.Parse(id))
                            .ToList();
                        
                        if (tagIdsInt.Any())
                        {
                            posts = posts.Where(post => 
                                post.Tags != null && 
                                post.Tags.Any(tag => tagIdsInt.Contains(tag.TagId))
                            ).ToList();
                        }
                    }

                    // Đảm bảo tất cả post có thuộc tính Id được set
                    foreach (var post in posts)
                    {
                        if (string.IsNullOrEmpty(post.Id))
                            post.Id = post.PostId.ToString();
                        
                        // Xử lý DefaultImageUrl
                        if (post.DefaultImage != null)
                        {
                            post.DefaultImageUrl = post.DefaultImage.ImageUrl;
                        }
                        else if (post.Images != null && post.Images.Any())
                        {
                            post.DefaultImageUrl = post.Images.FirstOrDefault()?.ImageUrl;
                        }
                    }
                    
                    Console.WriteLine($"Returning {posts.Count} posts after filtering");
                    return posts;
                }
                
                return new List<PostViewModel>();
                
                if (response != null)
                {
                    // Lọc thêm theo tags nếu cần (vì OData không dễ dàng filter theo collection)
                    if (filter.TagIds != null && filter.TagIds.Any())
                    {
                        var tagIdsInt = filter.TagIds
                            .Where(id => int.TryParse(id, out _))
                            .Select(id => int.Parse(id))
                            .ToList();
                        
                        if (tagIdsInt.Any())
                        {
                            response.Items = response.Items.Where(post => 
                                post.Tags != null && 
                                post.Tags.Any(tag => tagIdsInt.Contains(tag.TagId))
                            ).ToList();
                        }
                    }

                    // Đảm bảo tất cả post có thuộc tính Id được set
                    foreach (var post in response.Items)
                    {
                        if (string.IsNullOrEmpty(post.Id))
                            post.Id = post.PostId.ToString();
                        
                        // Xử lý DefaultImageUrl
                        if (post.DefaultImage != null)
                        {
                            post.DefaultImageUrl = post.DefaultImage.ImageUrl;
                        }
                        else if (post.Images != null && post.Images.Any())
                        {
                            post.DefaultImageUrl = post.Images.FirstOrDefault()?.ImageUrl;
                        }
                    }
                    
                    Console.WriteLine($"Final result count: {response.Items.Count}");
                    return response.Items;
                }
                
                return new List<PostViewModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPostsWithODataAsync: {ex.Message}");
                return new List<PostViewModel>();
            }
        }


        private async Task<string> SaveImageAsync(IFormFile imageFile, string webRootPath)
        {
            // Create directory if not exists
            var postImagesDir = Path.Combine(webRootPath, "images", "posts");
            if (!Directory.Exists(postImagesDir))
            {
                Directory.CreateDirectory(postImagesDir);
            }

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
            var filePath = Path.Combine(postImagesDir, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Return relative URL
            return $"/images/posts/{fileName}";
        }
    }
} 