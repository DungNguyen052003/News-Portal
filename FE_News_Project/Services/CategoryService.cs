using FE_News_Project.Models;
using System.Text;
using Newtonsoft.Json;

namespace FE_News_Project.Services
{
    public class CategoryService
    {
        private readonly ApiService _apiService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _baseUrl = "api/categories";

        public CategoryService(ApiService apiService, IHttpContextAccessor httpContextAccessor)
        {
            _apiService = apiService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CategoryListViewModel> GetAllCategoriesAsync()
        {
            var categories = await _apiService.GetAsync<List<CategoryDetailViewModel>>(_baseUrl);
            return new CategoryListViewModel { Categories = categories ?? new List<CategoryDetailViewModel>() };
        }

        public async Task<CategoryDetailViewModel> GetCategoryByIdAsync(int id)
        {
            return await _apiService.GetAsync<CategoryDetailViewModel>($"{_baseUrl}/{id}");
        }

        public async Task<ApiResponse> CreateCategoryAsync(CategoryCreateViewModel model)
        {
            try
            {
                // Gọi API để tạo danh mục mới
                var response = await _apiService.PostAsync<ApiResponse>(_baseUrl, model);
                
                // Ghi log kết quả API để debug
                Console.WriteLine($"API Response: {JsonConvert.SerializeObject(response)}");
                
                if (response == null)
                {
                    // Kiểm tra xem danh mục đã được tạo thành công chưa
                    // bằng cách lấy danh sách danh mục và kiểm tra
                    var categories = await GetAllCategoriesAsync();
                    var newCategory = categories.Categories?.FirstOrDefault(c => 
                        c.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase));
                    
                    if (newCategory != null)
                    {
                        // Danh mục đã được tạo thành công
                        return new ApiResponse 
                        { 
                            IsSuccess = true, 
                            Message = "Tạo danh mục thành công",
                            Data = newCategory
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
                Console.WriteLine($"Exception in CreateCategoryAsync: {ex.Message}");
                return new ApiResponse 
                { 
                    IsSuccess = false, 
                    Message = $"Lỗi: {ex.Message}" 
                };
            }
        }

        public async Task<ApiResponse> UpdateCategoryAsync(CategoryUpdateViewModel model)
        {
            return await _apiService.PutAsync<ApiResponse>(_baseUrl, model);
        }

        public async Task<ApiResponse> DeleteCategoryAsync(int id)
        {
            return await _apiService.DeleteAsync<ApiResponse>($"{_baseUrl}/{id}");
        }

        public async Task<CategoryListViewModel> GetCategoriesWithPostCountAsync()
        {
            var categories = await _apiService.GetAsync<List<CategoryDetailViewModel>>($"{_baseUrl}/WithPostCount");
            return new CategoryListViewModel { Categories = categories ?? new List<CategoryDetailViewModel>() };
        }
    }
} 