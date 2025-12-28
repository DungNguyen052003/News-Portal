using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRN232_News_Project.DTOs;
using PRN232_News_Project.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PRN232_News_Project.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email hoặc mật khẩu không đúng"
                };
            }

            // Kiểm tra xác thực email
            if (!user.EmailConfirmed)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email chưa được xác thực. Vui lòng kiểm tra hộp thư để xác thực email."
                };
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email hoặc mật khẩu không đúng"
                };
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("UserId", user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var token = GetToken(authClaims);
            var expiration = DateTime.Now.AddHours(3);

            return new AuthResponseDTO
            {
                IsSuccess = true,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserId = user.Id,
                UserName = user.UserName,
                Roles = userRoles,
                Expiration = expiration,
                Message = "Đăng nhập thành công"
            };
        }

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO registerDto)
        {
            var userExists = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userExists != null)
            {
                // Kiểm tra nếu tài khoản đã tồn tại nhưng chưa xác thực email
                if (!userExists.EmailConfirmed)
                {
                    // Gửi lại email xác thực
                    await SendConfirmationEmailAsync(userExists);
                    
                    return new AuthResponseDTO
                    {
                        IsSuccess = true,
                        Message = "Email đã được đăng ký trước đó nhưng chưa xác thực. Chúng tôi đã gửi lại email xác thực, vui lòng kiểm tra hộp thư của bạn."
                    };
                }
                
                // Nếu email đã được xác thực, trả về thông báo lỗi
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email đã tồn tại"
                };
            }

            IdentityUser user = new()
            {
                Email = registerDto.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = registerDto.UserName, // Sử dụng UserName từ registerDto
                EmailConfirmed = false // Đặt là false để yêu cầu xác thực email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Đăng ký không thành công: {errors}"
                };
            }

            // Assign Reader role by default
            if (await _roleManager.RoleExistsAsync("Reader"))
            {
                await _userManager.AddToRoleAsync(user, "Reader");
            }

            // Gửi email xác thực
            await SendConfirmationEmailAsync(user);

            return new AuthResponseDTO
            {
                IsSuccess = true,
                Message = "Đăng ký thành công. Vui lòng kiểm tra email để xác thực tài khoản."
            };
        }

        public async Task<AuthResponseDTO> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Người dùng không tồn tại"
                };
            }

            // Giải mã token từ URL-safe format
            var decodedToken = WebEncoders.Base64UrlDecode(token);
            var normalToken = Encoding.UTF8.GetString(decodedToken);

            var result = await _userManager.ConfirmEmailAsync(user, normalToken);
            if (!result.Succeeded)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Xác thực email không thành công. Token có thể đã hết hạn."
                };
            }

            return new AuthResponseDTO
            {
                IsSuccess = true,
                Message = "Xác thực email thành công. Bạn có thể đăng nhập ngay bây giờ."
            };
        }

        public async Task<AuthResponseDTO> ResendEmailConfirmationTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email không tồn tại trong hệ thống"
                };
            }

            if (user.EmailConfirmed)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = "Email đã được xác thực trước đó"
                };
            }

            await SendConfirmationEmailAsync(user);

            return new AuthResponseDTO
            {
                IsSuccess = true,
                Message = "Email xác thực đã được gửi lại. Vui lòng kiểm tra hộp thư của bạn."
            };
        }

        public async Task<AuthResponseDTO> GoogleLoginAsync(string idToken)
        {
            try
            {
                // Xác thực token Google
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _configuration["GoogleAuth:ClientId"] ?? string.Empty }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
                if (payload == null)
                {
                    return new AuthResponseDTO
                    {
                        IsSuccess = false,
                        Message = "Token Google không hợp lệ"
                    };
                }

                // Kiểm tra xem người dùng đã tồn tại trong hệ thống chưa
                var user = await _userManager.FindByEmailAsync(payload.Email);
                if (user == null)
                {
                    // Tạo người dùng mới nếu chưa tồn tại
                    user = new IdentityUser
                    {
                        Email = payload.Email,
                        UserName = payload.Email,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        EmailConfirmed = true // Đã xác thực qua Google
                    };

                    var result = await _userManager.CreateAsync(user);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        return new AuthResponseDTO
                        {
                            IsSuccess = false,
                            Message = $"Đăng nhập với Google không thành công: {errors}"
                        };
                    }

                    // Gán vai trò Reader cho người dùng mới
                    if (await _roleManager.RoleExistsAsync("Reader"))
                    {
                        await _userManager.AddToRoleAsync(user, "Reader");
                    }
                }

                // Tạo token JWT
                var userRoles = await _userManager.GetRolesAsync(user);
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim("UserId", user.Id),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                foreach (var userRole in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }

                // Thêm thông tin từ Google
                authClaims.Add(new Claim("GoogleId", payload.Subject));
                if (!string.IsNullOrEmpty(payload.Name))
                    authClaims.Add(new Claim("FullName", payload.Name));
                if (!string.IsNullOrEmpty(payload.Picture))
                    authClaims.Add(new Claim("Picture", payload.Picture));

                var token = GetToken(authClaims);
                var expiration = DateTime.Now.AddHours(3);

                return new AuthResponseDTO
                {
                    IsSuccess = true,
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    UserId = user.Id,
                    UserName = user.UserName,
                    Roles = userRoles,
                    Expiration = expiration,
                    Message = "Đăng nhập với Google thành công"
                };
            }
            catch (Exception ex)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Lỗi xác thực Google: {ex.Message}"
                };
            }
        }

        public async Task<bool> AssignRoleAsync(string email, string role)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                return false;
            }

            await _userManager.AddToRoleAsync(user, role);
            return true;
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Enumerable.Empty<string>();
            }

            return await _userManager.GetRolesAsync(user);
        }

        private JwtSecurityToken GetToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"] ?? "DefaultSecretKey123456789012345678901234"));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return token;
        }

        private async Task SendConfirmationEmailAsync(IdentityUser user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            
            // Mã hóa token để an toàn khi truyền qua URL
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            
            // Sử dụng port 5001 cho API backend
            var backendUrl = "https://localhost:5001";
            var callbackUrl = $"{backendUrl}/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

            var emailBody = $@"
                <h2>Xác thực tài khoản của bạn</h2>
                <p>Cảm ơn bạn đã đăng ký tài khoản trên hệ thống của chúng tôi.</p>
                <p>Để hoàn tất quá trình đăng ký, vui lòng nhấn vào liên kết dưới đây để xác thực email của bạn:</p>
                <p><a href='{callbackUrl}'>Nhấn vào đây để xác thực email</a></p>
                <p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.</p>
                <p>Trân trọng,</p>
                <p>Đội ngũ PRN232 News Portal</p>
            ";

            await _emailService.SendEmailAsync(user.Email!, "Xác thực tài khoản", emailBody);
        }
    }
} 