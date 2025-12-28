using FE_News_Project.Models;
using Newtonsoft.Json;

namespace FE_News_Project.Services
{
    public class TagService
    {
        private readonly ApiService _apiService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _baseUrl = "api/tags";

        public TagService(ApiService apiService, IHttpContextAccessor httpContextAccessor)
        {
            _apiService = apiService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<TagListViewModel> GetAllTagsAsync()
        {
            var tags = await _apiService.GetAsync<List<TagDetailViewModel>>(_baseUrl);
            return new TagListViewModel { Tags = tags ?? new List<TagDetailViewModel>() };
        }

        public async Task<TagDetailViewModel> GetTagByIdAsync(int id)
        {
            return await _apiService.GetAsync<TagDetailViewModel>($"{_baseUrl}/{id}");
        }

        public async Task<ApiResponse> CreateTagAsync(TagCreateViewModel model)
        {
            try
            {
                // Gọi API để tạo thẻ mới
                var response = await _apiService.PostAsync<ApiResponse>(_baseUrl, model);
                
                // Ghi log kết quả API để debug
                Console.WriteLine($"API Response: {JsonConvert.SerializeObject(response)}");
                
                if (response == null)
                {
                    // Kiểm tra xem thẻ đã được tạo thành công chưa
                    // bằng cách lấy danh sách thẻ và kiểm tra
                    var tags = await GetAllTagsAsync();
                    var newTag = tags.Tags?.FirstOrDefault(t => 
                        t.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase));
                    
                    if (newTag != null)
                    {
                        // Thẻ đã được tạo thành công
                        return new ApiResponse 
                        { 
                            IsSuccess = true, 
                            Message = "Tạo thẻ thành công",
                            Data = newTag
                        };
                    }
                }
                
                return response ?? new ApiResponse 
                { 
                    IsSuccess = false, 
                    Message = "Không nhận được phản hồi từ API" 
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreateTagAsync: {ex.Message}");
                return new ApiResponse 
                { 
                    IsSuccess = false, 
                    Message = $"Lỗi: {ex.Message}" 
                };
            }
        }

        public async Task<ApiResponse> UpdateTagAsync(TagUpdateViewModel model)
        {
            return await _apiService.PutAsync<ApiResponse>(_baseUrl, model);
        }

        public async Task<ApiResponse> DeleteTagAsync(int id)
        {
            return await _apiService.DeleteAsync<ApiResponse>($"{_baseUrl}/{id}");
        }

        public async Task<TagListViewModel> GetTagsWithPostCountAsync()
        {
            var tags = await _apiService.GetAsync<List<TagDetailViewModel>>($"{_baseUrl}/WithPostCount");
            return new TagListViewModel { Tags = tags ?? new List<TagDetailViewModel>() };
        }

        public async Task<TagListViewModel> GetPopularTagsAsync(int count)
        {
            var tags = await _apiService.GetAsync<List<TagDetailViewModel>>($"{_baseUrl}/Popular/{count}");
            return new TagListViewModel { Tags = tags ?? new List<TagDetailViewModel>() };
        }
    }
} 