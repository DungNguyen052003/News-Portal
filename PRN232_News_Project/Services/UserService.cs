using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;

namespace PRN232_News_Project.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserService(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<UserListDTO> GetUsersAsync(int pageIndex = 1, int pageSize = 10, string searchTerm = null)
        {
            var query = _userManager.Users.AsQueryable();

            // Tìm kiếm theo email hoặc username nếu có searchTerm
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u => u.Email.Contains(searchTerm) || u.UserName.Contains(searchTerm));
            }

            // Đếm tổng số bản ghi
            var totalCount = await query.CountAsync();

            // Phân trang
            var users = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Chuyển đổi sang DTO
            var userDtos = new List<UserDTO>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userDto = new UserDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed,
                    IsActive = !user.LockoutEnabled || !user.LockoutEnd.HasValue || user.LockoutEnd <= DateTimeOffset.UtcNow,
                    Roles = roles.ToList(),
                    CreatedAt = user.LockoutEnd.HasValue ? user.LockoutEnd.Value.DateTime : null
                };
                userDtos.Add(userDto);
            }

            return new UserListDTO
            {
                Users = userDtos,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            // Lấy tất cả người dùng từ database
            var users = await _userManager.Users.ToListAsync();

            // Chuyển đổi sang DTO
            var userDtos = new List<UserDTO>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userDto = new UserDTO
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed,
                    IsActive = !user.LockoutEnabled || !user.LockoutEnd.HasValue || user.LockoutEnd <= DateTimeOffset.UtcNow,
                    Roles = roles.ToList(),
                    CreatedAt = user.LockoutEnd.HasValue ? user.LockoutEnd.Value.DateTime : null
                };
                userDtos.Add(userDto);
            }

            return userDtos;
        }

        public async Task<UserDTO> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
            return new UserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                IsActive = !user.LockoutEnabled || !user.LockoutEnd.HasValue || user.LockoutEnd <= DateTimeOffset.UtcNow,
                Roles = roles.ToList(),
                CreatedAt = user.LockoutEnd.HasValue ? user.LockoutEnd.Value.DateTime : null
            };
        }

        public async Task<ApiResponseDTO> CreateUserAsync(CreateUserDTO createUserDto)
        {
            // Kiểm tra email đã tồn tại chưa
            var existingUser = await _userManager.FindByEmailAsync(createUserDto.Email);
            if (existingUser != null)
            {
                return ApiResponseDTO.Failure("Email đã tồn tại trong hệ thống");
            }

            // Tạo người dùng mới
            var newUser = new IdentityUser
            {
                UserName = createUserDto.Email,
                Email = createUserDto.Email,
                EmailConfirmed = true // Admin tạo nên mặc định đã xác thực email
            };

            var result = await _userManager.CreateAsync(newUser, createUserDto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return ApiResponseDTO.Failure($"Không thể tạo người dùng: {errors}");
            }

            // Gán vai trò cho người dùng
            if (createUserDto.Roles != null && createUserDto.Roles.Any())
            {
                foreach (var role in createUserDto.Roles)
                {
                    // Kiểm tra role có tồn tại không
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(newUser, role);
                    }
                }
            }
            else
            {
                // Mặc định gán vai trò Reader
                if (await _roleManager.RoleExistsAsync("Reader"))
                {
                    await _userManager.AddToRoleAsync(newUser, "Reader");
                }
            }

            return ApiResponseDTO.Success("Tạo người dùng thành công");
        }

        public async Task<ApiResponseDTO> UpdateUserAsync(string userId, UpdateUserDTO updateUserDto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Cập nhật email nếu có thay đổi
            if (!string.IsNullOrEmpty(updateUserDto.Email) && user.Email != updateUserDto.Email)
            {
                // Kiểm tra email mới đã tồn tại chưa
                var existingUser = await _userManager.FindByEmailAsync(updateUserDto.Email);
                if (existingUser != null && existingUser.Id != userId)
                {
                    return ApiResponseDTO.Failure("Email đã tồn tại trong hệ thống");
                }

                user.Email = updateUserDto.Email;
                user.UserName = updateUserDto.Email;
                user.NormalizedEmail = updateUserDto.Email.ToUpper();
                user.NormalizedUserName = updateUserDto.Email.ToUpper();
            }

            // Cập nhật mật khẩu nếu có
            if (!string.IsNullOrEmpty(updateUserDto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, updateUserDto.Password);
                if (!resetResult.Succeeded)
                {
                    var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
                    return ApiResponseDTO.Failure($"Không thể cập nhật mật khẩu: {errors}");
                }
            }

            // Cập nhật trạng thái kích hoạt
            if (!updateUserDto.IsActive)
            {
                await DeactivateUserAsync(userId);
            }
            else
            {
                await ActivateUserAsync(userId);
            }

            // Cập nhật vai trò nếu có
            if (updateUserDto.Roles != null && updateUserDto.Roles.Any())
            {
                // Xóa tất cả vai trò hiện tại
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                // Thêm vai trò mới
                foreach (var role in updateUserDto.Roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            // Lưu các thay đổi
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                return ApiResponseDTO.Failure($"Không thể cập nhật người dùng: {errors}");
            }

            return ApiResponseDTO.Success("Cập nhật người dùng thành công");
        }

        // Phương thức mới chỉ cập nhật thông tin cơ bản
        public async Task<ApiResponseDTO> UpdateUserInfoAsync(string userId, UpdateUserInfoDTO updateUserInfoDto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Cập nhật email nếu có thay đổi
            if (!string.IsNullOrEmpty(updateUserInfoDto.Email) && user.Email != updateUserInfoDto.Email)
            {
                // Kiểm tra email mới đã tồn tại chưa
                var existingUser = await _userManager.FindByEmailAsync(updateUserInfoDto.Email);
                if (existingUser != null && existingUser.Id != userId)
                {
                    return ApiResponseDTO.Failure("Email đã tồn tại trong hệ thống");
                }

                user.Email = updateUserInfoDto.Email;
                user.NormalizedEmail = updateUserInfoDto.Email.ToUpper();
                
                // Chỉ set username bằng email nếu không có UserName riêng được cung cấp
                if (string.IsNullOrEmpty(updateUserInfoDto.UserName))
                {
                    user.UserName = updateUserInfoDto.Email;
                    user.NormalizedUserName = updateUserInfoDto.Email.ToUpper();
                }
            }

            // Cập nhật UserName nếu có thay đổi
            if (!string.IsNullOrEmpty(updateUserInfoDto.UserName) && user.UserName != updateUserInfoDto.UserName)
            {
                // Kiểm tra UserName mới đã tồn tại chưa (nếu khác với email)
                if (updateUserInfoDto.UserName != user.Email)
                {
                    var existingUser = await _userManager.FindByNameAsync(updateUserInfoDto.UserName);
                    if (existingUser != null && existingUser.Id != userId)
                    {
                        return ApiResponseDTO.Failure("Tên người dùng đã tồn tại trong hệ thống");
                    }
                }
                
                // Cập nhật UserName trực tiếp mà không qua validation của Identity
                user.UserName = updateUserInfoDto.UserName;
                user.NormalizedUserName = _userManager.NormalizeName(updateUserInfoDto.UserName);
            }

            // Cập nhật trạng thái kích hoạt
            if (!updateUserInfoDto.IsActive)
            {
                await DeactivateUserAsync(userId);
            }
            else
            {
                await ActivateUserAsync(userId);
            }

            // Cập nhật vai trò nếu có
            if (updateUserInfoDto.Roles != null && updateUserInfoDto.Roles.Any())
            {
                // Xóa tất cả vai trò hiện tại
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                // Thêm vai trò mới
                foreach (var role in updateUserInfoDto.Roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            // Lưu các thay đổi trực tiếp vào database để bypass UserValidator
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return ApiResponseDTO.Failure($"Không thể cập nhật thông tin người dùng: {ex.Message}");
            }

            return ApiResponseDTO.Success("Cập nhật thông tin người dùng thành công");
        }

        // Phương thức mới chỉ cập nhật mật khẩu
        public async Task<ApiResponseDTO> UpdatePasswordAsync(string userId, UpdatePasswordDTO updatePasswordDto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Cập nhật mật khẩu
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, updatePasswordDto.Password);
            if (!resetResult.Succeeded)
            {
                var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
                return ApiResponseDTO.Failure($"Không thể cập nhật mật khẩu: {errors}");
            }

    return ApiResponseDTO.Success("Cập nhật mật khẩu thành công");
}

// Phương thức mới để cập nhật profile của user
public async Task<ApiResponseDTO> UpdateProfileAsync(string userId, UpdateProfileDTO updateProfileDto)
{
    var user = await _userManager.FindByIdAsync(userId);
    if (user == null)
    {
        return ApiResponseDTO.Failure("Không tìm thấy người dùng");
    }

    // Cập nhật UserName
    if (!string.IsNullOrEmpty(updateProfileDto.UserName) && user.UserName != updateProfileDto.UserName)
    {
        // Kiểm tra UserName mới đã tồn tại chưa (nếu khác với email)
        if (updateProfileDto.UserName != user.Email)
        {
            var existingUser = await _userManager.FindByNameAsync(updateProfileDto.UserName);
            if (existingUser != null && existingUser.Id != userId)
            {
                return ApiResponseDTO.Failure("Tên người dùng đã tồn tại trong hệ thống");
            }
        }
        
        // Cập nhật UserName trực tiếp mà không qua validation của Identity
        user.UserName = updateProfileDto.UserName;
        user.NormalizedUserName = _userManager.NormalizeName(updateProfileDto.UserName);
    }

    // Cập nhật mật khẩu nếu có
    if (!string.IsNullOrEmpty(updateProfileDto.NewPassword))
    {
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await _userManager.ResetPasswordAsync(user, token, updateProfileDto.NewPassword);
        
        if (!resetResult.Succeeded)
        {
            var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
            return ApiResponseDTO.Failure($"Không thể cập nhật mật khẩu: {errors}");
        }
    }

    // Lưu trực tiếp vào database để bypass UserValidator
    try
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        return ApiResponseDTO.Failure($"Không thể cập nhật thông tin: {ex.Message}");
    }

    return ApiResponseDTO.Success("Cập nhật thông tin cá nhân thành công");
}        public async Task<ApiResponseDTO> DeactivateUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Kiểm tra nếu người dùng là Admin mặc định
            var adminEmail = "admin@newsportal.com";
            if (user.Email == adminEmail)
            {
                return ApiResponseDTO.Failure("Không thể vô hiệu hóa tài khoản Admin mặc định");
            }

            // Vô hiệu hóa tài khoản bằng cách khóa
            var result = await _userManager.SetLockoutEnabledAsync(user, true);
            if (!result.Succeeded)
            {
                return ApiResponseDTO.Failure("Không thể vô hiệu hóa tài khoản");
            }

            // Đặt thời gian khóa là 100 năm (vô thời hạn)
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));

            return ApiResponseDTO.Success("Vô hiệu hóa tài khoản thành công");
        }

        public async Task<ApiResponseDTO> ActivateUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Hủy khóa tài khoản
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.SetLockoutEnabledAsync(user, false);

            return ApiResponseDTO.Success("Kích hoạt tài khoản thành công");
        }

        public async Task<ApiResponseDTO> AssignRolesAsync(string userId, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ApiResponseDTO.Failure("Không tìm thấy người dùng");
            }

            // Xóa tất cả vai trò hiện tại
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Thêm vai trò mới
            if (roles != null && roles.Any())
            {
                foreach (var role in roles)
                {
                    if (await _roleManager.RoleExistsAsync(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }
            else
            {
                // Mặc định gán vai trò Reader nếu không có vai trò nào được chỉ định
                if (await _roleManager.RoleExistsAsync("Reader"))
                {
                    await _userManager.AddToRoleAsync(user, "Reader");
                }
            }

            return ApiResponseDTO.Success("Cập nhật vai trò thành công");
        }

        public async Task<List<string>> GetAllRolesAsync()
        {
            return await _roleManager.Roles.Select(r => r.Name).ToListAsync();
        }
    }
} 