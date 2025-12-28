using FE_News_Project.Models;
using System.Net.Http.Json;

namespace FE_News_Project.Services
{
    public class UserService
    {
        private readonly ApiService _apiService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _baseUrl = "api/user";

        public UserService(ApiService apiService, IHttpContextAccessor httpContextAccessor)
        {
            _apiService = apiService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserListViewModel> GetUsersAsync(int pageIndex = 1, int pageSize = 10, string searchTerm = null)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "pageIndex", pageIndex.ToString() },
                { "pageSize", pageSize.ToString() }
            };

            if (!string.IsNullOrEmpty(searchTerm))
            {
                queryParams.Add("searchTerm", searchTerm);
            }

            var response = await _apiService.GetAsync<UserListViewModel>(_baseUrl, queryParams);
            return response;
        }

        public async Task<List<UserViewModel>> GetAllUsersAsync()
        {
            var response = await _apiService.GetAsync<List<UserViewModel>>($"{_baseUrl}/all");
            return response ?? new List<UserViewModel>();
        }

        public async Task<UserViewModel> GetUserByIdAsync(string userId)
        {
            // Sử dụng ProfileController để user có thể xem thông tin của chính mình
            var response = await _apiService.GetAsync<UserViewModel>($"api/profile/{userId}");
            return response;
        }

        public async Task<ApiResponse> CreateUserAsync(CreateUserViewModel model)
        {
            var response = await _apiService.PostAsync<ApiResponse>(_baseUrl, model);
            return response;
        }

        public async Task<ApiResponse> UpdateUserAsync(string userId, EditUserViewModel model)
        {
            try
            {
                Console.WriteLine($"UserService.UpdateUserAsync: Cập nhật người dùng {userId}");
                Console.WriteLine($"Dữ liệu gửi đi: Email={model.Email}, Roles={string.Join(",", model.Roles ?? new List<string>())}, IsActive={model.IsActive}");
                Console.WriteLine($"Password: {(string.IsNullOrEmpty(model.Password) ? "Trống" : "Có giá trị")}");
                
                // Nếu mật khẩu trống, chỉ cập nhật thông tin cơ bản
                if (string.IsNullOrEmpty(model.Password) || model.Password == "NO_CHANGE")
                {
                    return await UpdateUserInfoAsync(userId, model);
                }
                
                // Nếu có mật khẩu, cập nhật cả thông tin và mật khẩu
                var response = await _apiService.PutAsync<ApiResponse>($"{_baseUrl}/{userId}", model);
                
                if (response != null)
                {
                    Console.WriteLine($"Kết quả API: IsSuccess={response.IsSuccess}, Message={response.Message}");
                }
                else
                {
                    Console.WriteLine("Phản hồi từ API là null");
                }
                
                return response ?? new ApiResponse { IsSuccess = false, Message = "Không nhận được phản hồi từ API" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong UserService.UpdateUserAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new ApiResponse { IsSuccess = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // Phương thức mới để chỉ cập nhật thông tin cơ bản (không bao gồm mật khẩu)
        public async Task<ApiResponse> UpdateUserInfoAsync(string userId, EditUserViewModel model)
        {
            try
            {
                Console.WriteLine($"UserService.UpdateUserInfoAsync: Chỉ cập nhật thông tin cơ bản cho người dùng {userId}");
                
                // Tạo object mới chỉ chứa thông tin cơ bản
                var basicInfo = new
                {
                    Email = model.Email,
                    Roles = model.Roles,
                    IsActive = model.IsActive
                };
                
                var response = await _apiService.PutAsync<ApiResponse>($"{_baseUrl}/{userId}/info", basicInfo);
                
                if (response != null)
                {
                    Console.WriteLine($"Kết quả API cập nhật thông tin: IsSuccess={response.IsSuccess}, Message={response.Message}");
                }
                else
                {
                    Console.WriteLine("Phản hồi từ API là null khi cập nhật thông tin cơ bản");
                }
                
                return response ?? new ApiResponse { IsSuccess = false, Message = "Không nhận được phản hồi từ API" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong UserService.UpdateUserInfoAsync: {ex.Message}");
                return new ApiResponse { IsSuccess = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        // Phương thức mới để chỉ cập nhật mật khẩu
        public async Task<ApiResponse> UpdatePasswordAsync(string userId, string password, string confirmPassword)
        {
            try
            {
                Console.WriteLine($"UserService.UpdatePasswordAsync: Cập nhật mật khẩu cho người dùng {userId}");
                
                var passwordModel = new
                {
                    Password = password,
                    ConfirmPassword = confirmPassword
                };
                
                var response = await _apiService.PutAsync<ApiResponse>($"{_baseUrl}/{userId}/password", passwordModel);
                
                if (response != null)
                {
                    Console.WriteLine($"Kết quả API cập nhật mật khẩu: IsSuccess={response.IsSuccess}, Message={response.Message}");
                }
                else
                {
                    Console.WriteLine("Phản hồi từ API là null khi cập nhật mật khẩu");
                }
                
                return response ?? new ApiResponse { IsSuccess = false, Message = "Không nhận được phản hồi từ API" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong UserService.UpdatePasswordAsync: {ex.Message}");
                return new ApiResponse { IsSuccess = false, Message = $"Lỗi: {ex.Message}" };
            }
        }

        public async Task<ApiResponse> DeactivateUserAsync(string userId)
        {
            var response = await _apiService.DeleteAsync<ApiResponse>($"{_baseUrl}/{userId}");
            return response;
        }

        public async Task<ApiResponse> ActivateUserAsync(string userId)
        {
            var response = await _apiService.PostAsync<ApiResponse>($"{_baseUrl}/{userId}/activate", null);
            return response;
        }

        public async Task<ApiResponse> AssignRolesAsync(string userId, List<string> roles)
        {
            var response = await _apiService.PostAsync<ApiResponse>($"{_baseUrl}/{userId}/roles", roles);
            return response;
        }

        public async Task<List<string>> GetAllRolesAsync()
        {
            var response = await _apiService.GetAsync<List<string>>($"{_baseUrl}/roles");
            return response;
        }

        // Phương thức cập nhật profile của user hiện tại
        public async Task<ApiResponse> UpdateProfileAsync(string userId, ProfileViewModel profile)
        {
            try
            {
                Console.WriteLine($"UserService.UpdateProfileAsync: Cập nhật profile cho người dùng {userId}");
                
                var profileData = new
                {
                    UserName = profile.UserName,
                    NewPassword = profile.NewPassword
                };

                var response = await _apiService.PutAsync<ApiResponse>($"api/profile/{userId}", profileData);
                if (response != null)
                {
                    Console.WriteLine($"Kết quả API cập nhật profile: IsSuccess={response.IsSuccess}, Message={response.Message}");
                }
                else
                {
                    Console.WriteLine("Phản hồi từ API là null khi cập nhật profile");
                }
                return response ?? new ApiResponse { IsSuccess = false, Message = "Không nhận được phản hồi từ API" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong UserService.UpdateProfileAsync: {ex.Message}");
                return new ApiResponse { IsSuccess = false, Message = $"Lỗi: {ex.Message}" };
            }
        }
    }
} 