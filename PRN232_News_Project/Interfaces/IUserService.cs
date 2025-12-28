using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface IUserService
    {
        Task<UserListDTO> GetUsersAsync(int pageIndex = 1, int pageSize = 10, string searchTerm = null);
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<UserDTO> GetUserByIdAsync(string userId);
        Task<ApiResponseDTO> CreateUserAsync(CreateUserDTO createUserDto);
        Task<ApiResponseDTO> UpdateUserAsync(string userId, UpdateUserDTO updateUserDto);
        Task<ApiResponseDTO> UpdateUserInfoAsync(string userId, UpdateUserInfoDTO updateUserInfoDto);
        Task<ApiResponseDTO> UpdatePasswordAsync(string userId, UpdatePasswordDTO updatePasswordDto);
        Task<ApiResponseDTO> UpdateProfileAsync(string userId, UpdateProfileDTO updateProfileDto);
        Task<ApiResponseDTO> DeactivateUserAsync(string userId);
        Task<ApiResponseDTO> ActivateUserAsync(string userId);
        Task<ApiResponseDTO> AssignRolesAsync(string userId, List<string> roles);
        Task<List<string>> GetAllRolesAsync();
    }
} 