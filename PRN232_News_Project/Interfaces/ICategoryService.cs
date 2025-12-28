using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO>> GetAllCategoriesAsync();
        Task<CategoryDTO?> GetCategoryByIdAsync(int id);
        Task<CategoryDTO> CreateCategoryAsync(CategoryCreateDTO categoryDto);
        Task<CategoryDTO?> UpdateCategoryAsync(CategoryUpdateDTO categoryDto);
        Task<bool> DeleteCategoryAsync(int id);
        Task<bool> CategoryExistsAsync(int id);
        Task<bool> CategoryNameExistsAsync(string name);
        Task<IEnumerable<CategoryDTO>> GetCategoriesWithPostCountAsync();
    }
} 