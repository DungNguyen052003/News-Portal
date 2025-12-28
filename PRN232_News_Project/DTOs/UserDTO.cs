using System.ComponentModel.DataAnnotations;

namespace PRN232_News_Project.DTOs
{
    public class UserDTO
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool IsActive { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public DateTime? CreatedAt { get; set; }
    }

    public class UserListDTO
    {
        public List<UserDTO> Users { get; set; } = new List<UserDTO>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public class CreateUserDTO
    {
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải có ít nhất {2} ký tự", MinimumLength = 6)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [Compare("Password", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class UpdateUserDTO
    {
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp")]
        public string ConfirmPassword { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
        
        public bool IsActive { get; set; } = true;
    }

    // DTO mới chỉ cho việc cập nhật thông tin cơ bản
    public class UpdateUserInfoDTO
    {
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        // Thêm UserName để cho phép cập nhật tên người dùng
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public List<string> Roles { get; set; } = new List<string>();
        
        public bool IsActive { get; set; } = true;
    }

    // DTO mới chỉ cho việc cập nhật mật khẩu
    public class UpdatePasswordDTO
    {
        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải có ít nhất {2} ký tự", MinimumLength = 6)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [Compare("Password", ErrorMessage = "Mật khẩu và xác nhận mật khẩu không khớp")]
        public string ConfirmPassword { get; set; }
    }

    public class AssignRoleDTO
    {
        [Required(ErrorMessage = "ID người dùng là bắt buộc")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public List<string> Roles { get; set; } = new List<string>();
    }

    // DTO mới cho việc cập nhật profile của user
    public class UpdateProfileDTO
    {
        [Required(ErrorMessage = "Tên người dùng là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên người dùng không được vượt quá 50 ký tự")]
        public string UserName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Mật khẩu mới phải có ít nhất {2} ký tự", MinimumLength = 6)]
        public string? NewPassword { get; set; }
    }
} 