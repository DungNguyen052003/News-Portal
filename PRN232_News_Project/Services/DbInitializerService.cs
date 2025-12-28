using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PRN232_News_Project.Data;

namespace PRN232_News_Project.Services
{
    public class DbInitializerService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DbInitializerService> _logger;

        public DbInitializerService(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<DbInitializerService> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Đảm bảo database đã được tạo và áp dụng migrations
            await dbContext.Database.MigrateAsync();

            // Khởi tạo các roles
            await InitializeRolesAsync(roleManager);

            // Khởi tạo tài khoản mặc định
            await InitializeDefaultAccountsAsync(userManager);
        }

        private async Task InitializeRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            _logger.LogInformation("Bắt đầu khởi tạo roles...");

            // Định nghĩa các roles và quyền hạn
            var roles = new Dictionary<string, string>
            {
                { "Admin", "Quyền quản trị cao nhất, có thể quản lý mọi thứ" },
                { "Manager", "Có thể quản lý bài viết, danh mục, thẻ và có thể đăng bài" },
                { "Writer", "Có thể đăng bài và quản lý bài viết của mình" },
                { "Reader", "Chỉ có thể đọc bài viết, like và comment" }
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Key))
                {
                    var identityRole = new IdentityRole(role.Key);
                    var result = await roleManager.CreateAsync(identityRole);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"Đã tạo role {role.Key}");
                    }
                    else
                    {
                        _logger.LogError($"Không thể tạo role {role.Key}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private async Task InitializeDefaultAccountsAsync(UserManager<IdentityUser> userManager)
        {
            _logger.LogInformation("Bắt đầu khởi tạo tài khoản mặc định...");

            // Khởi tạo tài khoản Admin
            await CreateDefaultUserAsync(userManager, "Admin");

            // Khởi tạo tài khoản Manager
            await CreateDefaultUserAsync(userManager, "Manager");
            
            // Khởi tạo tài khoản Writer
            if (_configuration.GetSection("DefaultAccounts:Writer").Exists())
            {
                await CreateDefaultUserAsync(userManager, "Writer");
            }
            
            // Khởi tạo tài khoản Reader
            if (_configuration.GetSection("DefaultAccounts:Reader").Exists())
            {
                await CreateDefaultUserAsync(userManager, "Reader");
            }
        }

        private async Task CreateDefaultUserAsync(UserManager<IdentityUser> userManager, string accountType)
        {
            var accountConfig = _configuration.GetSection($"DefaultAccounts:{accountType}");
            if (!accountConfig.Exists())
            {
                _logger.LogWarning($"Không tìm thấy cấu hình cho tài khoản {accountType}");
                return;
            }

            var email = accountConfig["Email"];
            var password = accountConfig["Password"];
            var role = accountConfig["Role"];

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                _logger.LogWarning($"Thiếu thông tin cấu hình cho tài khoản {accountType}");
                return;
            }

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                _logger.LogInformation($"Tài khoản {email} đã tồn tại, đang cập nhật...");
                
                // Đặt lại mật khẩu
                var resetToken = await userManager.GeneratePasswordResetTokenAsync(existingUser);
                var resetResult = await userManager.ResetPasswordAsync(existingUser, resetToken, password);
                
                if (!resetResult.Succeeded)
                {
                    _logger.LogError($"Không thể đặt lại mật khẩu cho {email}: {string.Join(", ", resetResult.Errors.Select(e => e.Description))}");
                }
                
                // Đảm bảo email đã được xác thực
                if (!existingUser.EmailConfirmed)
                {
                    existingUser.EmailConfirmed = true;
                    await userManager.UpdateAsync(existingUser);
                }

                // Đảm bảo có role đúng
                var userRoles = await userManager.GetRolesAsync(existingUser);
                if (!userRoles.Contains(role))
                {
                    // Xóa các roles hiện tại
                    await userManager.RemoveFromRolesAsync(existingUser, userRoles);
                    
                    // Thêm role mới
                    await userManager.AddToRoleAsync(existingUser, role);
                }
            }
            else
            {
                _logger.LogInformation($"Đang tạo tài khoản mới {email}...");
                
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    _logger.LogInformation($"Đã tạo tài khoản {email} thành công");
                    
                    // Gán role
                    await userManager.AddToRoleAsync(user, role);
                }
                else
                {
                    _logger.LogError($"Không thể tạo tài khoản {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
} 