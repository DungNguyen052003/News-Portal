using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface ITagService
    {
        Task<IEnumerable<TagDTO>> GetAllTagsAsync();
        Task<TagDTO?> GetTagByIdAsync(int id);
        Task<TagDTO> CreateTagAsync(TagCreateDTO tagDto);
        Task<TagDTO?> UpdateTagAsync(TagUpdateDTO tagDto);
        Task<bool> DeleteTagAsync(int id);
        Task<bool> TagExistsAsync(int id);
        Task<bool> TagNameExistsAsync(string name);
        Task<IEnumerable<TagDTO>> GetTagsWithPostCountAsync();
        Task<IEnumerable<TagDTO>> GetPopularTagsAsync(int count);
    }
} 