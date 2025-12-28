using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FE_News_Project.Services
{
    public class CommentService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public CommentService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<CommentsResponseDto?> GetCommentsByPostIdAsync(int postId)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/comment/post/{postId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<CommentsResponseDto>(content, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting comments: {ex.Message}");
            }
            
            return null;
        }

        public async Task<CommentResponseDto?> CreateCommentAsync(CreateCommentDto commentDto, string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(commentDto),
                Encoding.UTF8,
                "application/json");
            
            try
            {
                var response = await client.PostAsync($"{apiUrl}/api/comment", jsonContent);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<CommentResponseDto>(content, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating comment: {ex.Message}");
            }
            
            return null;
        }

        public async Task<CommentResponseDto?> UpdateCommentAsync(int commentId, UpdateCommentDto commentDto, string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(commentDto),
                Encoding.UTF8,
                "application/json");
            
            try
            {
                var response = await client.PutAsync($"{apiUrl}/api/comment/{commentId}", jsonContent);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<CommentResponseDto>(content, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating comment: {ex.Message}");
            }
            
            return null;
        }

        public async Task<ApiResponseDto?> DeleteCommentAsync(int commentId, string token)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            try
            {
                var response = await client.DeleteAsync($"{apiUrl}/api/comment/{commentId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<ApiResponseDto>(content, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting comment: {ex.Message}");
            }
            
            return null;
        }
    }

    public class CommentsResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public List<CommentDto>? Comments { get; set; }
    }

    public class CommentResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public CommentDto? Comment { get; set; }
    }

    public class ApiResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
    }

    public class CommentDto
    {
        public int CommentId { get; set; }
        public int PostId { get; set; }
        public string AuthorId { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string? AuthorPicture { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public List<CommentDto>? Replies { get; set; }
    }

    public class CreateCommentDto
    {
        public int PostId { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = null!;
    }

    public class UpdateCommentDto
    {
        public string Content { get; set; } = null!;
    }
} 