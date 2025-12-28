using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FE_News_Project.Services
{
    public class PostLikeService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ApiService _apiService;

        public PostLikeService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ApiService apiService)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _apiService = apiService;
        }

        public async Task<bool> HasUserLikedPostAsync(int postId, string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/PostLike/post/{postId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<PostLikeResponseDto>(content, options);
                    
                    return result?.IsLiked ?? false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking like status: {ex.Message}");
            }
            
            return false;
        }

        public async Task<PostLikeResponseDto?> ToggleLikeAsync(int postId, string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            // Sử dụng System.Text.Json để xử lý đúng ký tự UTF-8
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            
            var json = JsonSerializer.Serialize(new { postId }, options);
            var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
            
            try
            {
                var response = await client.PostAsync($"{apiUrl}/api/PostLike/toggle", jsonContent);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<PostLikeResponseDto>(content, options);
                    
                    // Sau khi toggle, lấy thông tin bài viết để cập nhật số lượng like
                    if (result != null && result.IsSuccess)
                    {
                        var post = await _apiService.GetAsync<PostLikeViewModel>($"api/posts/{postId}");
                        if (post != null)
                        {
                            result.TotalLikes = post.LikesCount;
                        }
                    }
                    
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error toggling like: {ex.Message}");
            }
            
            return null;
        }
    }

    public class PostLikeResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public int TotalLikes { get; set; }
        public bool IsLiked { get; set; }
    }
    
    public class PostLikeViewModel
    {
        public int PostId { get; set; }
        public int LikesCount { get; set; }
    }
} 