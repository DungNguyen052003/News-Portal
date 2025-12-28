using FE_News_Project.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace FE_News_Project.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthService(ApiService apiService, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IHttpClientFactory httpClientFactory)
        {
            _apiService = apiService;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<AuthResponse?> LoginAsync(LoginViewModel model)
        {
            var url = $"{_configuration["ApiSettings:AuthUrl"]}/login";
            var response = await _apiService.PostAsync<AuthResponse>(url, new
            {
                Email = model.Email,
                Password = model.Password
            });

            if (response != null && response.IsSuccess && !string.IsNullOrEmpty(response.Token))
            {
                // Lưu token và các thông tin cơ bản
                _httpContextAccessor.HttpContext?.Session.SetString("JWTToken", response.Token);
                _httpContextAccessor.HttpContext?.Session.SetString("UserId", response.UserId ?? string.Empty);
                _httpContextAccessor.HttpContext?.Session.SetString("UserName", response.UserName ?? string.Empty);
                
                // Lưu roles dưới dạng chuỗi phân cách bởi dấu phẩy
                if (response.Roles != null)
                {
                    _httpContextAccessor.HttpContext?.Session.SetString("UserRoles", string.Join(",", response.Roles));
                }

                // Lưu toàn bộ thông tin phản hồi vào session
                _httpContextAccessor.HttpContext?.Session.SetString("AuthResponse", JsonSerializer.Serialize(response));
                
                // Lưu thông tin người dùng đầy đủ vào session
                var user = new UserViewModel
                {
                    Id = response.UserId,
                    Email = response.UserName,
                    UserName = response.UserName,
                    Roles = response.Roles?.ToList() ?? new List<string>(),
                    IsActive = true,
                    EmailConfirmed = true
                };
                
                _httpContextAccessor.HttpContext?.Session.SetString("User", JsonSerializer.Serialize(user));
            }

            return response;
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterViewModel model)
        {
            // Kết hợp FirstName và LastName thành UserName
            string userName = $"{model.FirstName} {model.LastName}".Trim();

            var url = $"{_configuration["ApiSettings:AuthUrl"]}/register";
            var response = await _apiService.PostAsync<AuthResponse>(url, new
            {
                Email = model.Email,
                UserName = userName, // Gửi userName đã kết hợp
                Password = model.Password,
                ConfirmPassword = model.ConfirmPassword
            });

            return response;
        }

        public async Task<AuthResponse?> GoogleLoginAsync(string idToken)
        {
            var url = $"{_configuration["ApiSettings:AuthUrl"]}/google-login";
            var response = await _apiService.PostAsync<AuthResponse>(url, new { IdToken = idToken });

            if (response != null && response.IsSuccess && !string.IsNullOrEmpty(response.Token))
            {
                // Lưu token và các thông tin cơ bản
                _httpContextAccessor.HttpContext?.Session.SetString("JWTToken", response.Token);
                _httpContextAccessor.HttpContext?.Session.SetString("UserId", response.UserId ?? string.Empty);
                _httpContextAccessor.HttpContext?.Session.SetString("UserName", response.UserName ?? string.Empty);
                
                // Lưu roles dưới dạng chuỗi phân cách bởi dấu phẩy
                if (response.Roles != null)
                {
                    _httpContextAccessor.HttpContext?.Session.SetString("UserRoles", string.Join(",", response.Roles));
                }
                
                // Lưu toàn bộ thông tin phản hồi vào session
                _httpContextAccessor.HttpContext?.Session.SetString("AuthResponse", JsonSerializer.Serialize(response));
                
                // Lưu thông tin người dùng đầy đủ vào session
                var user = new UserViewModel
                {
                    Id = response.UserId,
                    Email = response.UserName,
                    UserName = response.UserName,
                    Roles = response.Roles?.ToList() ?? new List<string>(),
                    IsActive = true,
                    EmailConfirmed = true
                };
                
                _httpContextAccessor.HttpContext?.Session.SetString("User", JsonSerializer.Serialize(user));
            }

            return response;
        }

        public void Logout()
        {
            _httpContextAccessor.HttpContext?.Session.Remove("JWTToken");
            _httpContextAccessor.HttpContext?.Session.Remove("UserId");
            _httpContextAccessor.HttpContext?.Session.Remove("UserName");
            _httpContextAccessor.HttpContext?.Session.Remove("UserRoles");
            _httpContextAccessor.HttpContext?.Session.Remove("User");
            _httpContextAccessor.HttpContext?.Session.Remove("AuthResponse");
        }

        public bool IsAuthenticated()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");
            return !string.IsNullOrEmpty(token);
        }

        public string? GetUserId()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("UserId");
        }
        
        public string GetCurrentUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            return userId ?? string.Empty;
        }

        public string? GetUserName()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("UserName");
        }

        public bool IsInRole(string role)
        {
            var roles = _httpContextAccessor.HttpContext?.Session.GetString("UserRoles");
            if (string.IsNullOrEmpty(roles))
                return false;

            return roles.Split(',').Contains(role);
        }

        // Kiểm tra nếu người dùng có quyền Reader
        public bool IsReader()
        {
            return IsInRole("Reader") || IsWriter() || IsManager() || IsAdmin();
        }

        // Kiểm tra nếu người dùng có quyền Writer
        public bool IsWriter()
        {
            return IsInRole("Writer") || IsManager() || IsAdmin();
        }

        // Kiểm tra nếu người dùng có quyền Manager
        public bool IsManager()
        {
            return IsInRole("Manager") || IsAdmin();
        }

        // Kiểm tra nếu người dùng có quyền Admin
        public bool IsAdmin()
        {
            return IsInRole("Admin");
        }

        // Kiểm tra nếu người dùng có quyền tạo bài viết (chỉ Writer, Manager, Admin)
        public bool CanCreatePost()
        {
            return IsWriter() || IsManager() || IsAdmin();
        }

        // Kiểm tra nếu người dùng có quyền chỉnh sửa bài viết cụ thể
        public bool CanEditPost(string authorId)
        {
            if (IsManager() || IsAdmin())
                return true;
            
            if (GetCurrentUserId() == authorId)
                return true;
            
            return false;
        }

        // Kiểm tra nếu người dùng có quyền xóa bài viết cụ thể
        public bool CanDeletePost(string authorId)
        {
            return CanEditPost(authorId);
        }

        // Kiểm tra nếu người dùng có quyền xóa comment cụ thể
        public bool CanDeleteComment(string commentAuthorId, string postAuthorId)
        {
            if (IsManager() || IsAdmin())
                return true;
            
            if (GetCurrentUserId() == postAuthorId)
                return true;
            
            if (GetCurrentUserId() == commentAuthorId)
                return true;
            
            return false;
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            
            // Lấy token từ session
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return Enumerable.Empty<string>();
            }
            
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/auth/user-roles/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<UserRolesResponseModel>(content, options);
                    
                    return result?.Roles ?? Enumerable.Empty<string>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user roles: {ex.Message}");
            }
            
            return Enumerable.Empty<string>();
        }
    }

    public class UserRolesResponseModel
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public List<string>? Roles { get; set; }
    }
}