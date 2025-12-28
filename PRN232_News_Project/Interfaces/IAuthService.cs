using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto);
        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDto);
        Task<bool> AssignRoleAsync(string email, string role);
        Task<IEnumerable<string>> GetUserRolesAsync(string userId);
        Task<AuthResponseDTO> ConfirmEmailAsync(string userId, string token);
        Task<AuthResponseDTO> ResendEmailConfirmationTokenAsync(string email);
        Task<AuthResponseDTO> GoogleLoginAsync(string idToken);
    }
} 