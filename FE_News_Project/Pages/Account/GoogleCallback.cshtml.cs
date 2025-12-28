using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text.Json;

namespace FE_News_Project.Pages.Account
{
    public class GoogleCallbackModel : PageModel
    {
        private readonly AuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public GoogleCallbackModel(AuthService authService, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _authService = authService;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(string code, string error = null)
        {
            if (!string.IsNullOrEmpty(error))
            {
                TempData["ErrorMessage"] = $"Lỗi đăng nhập với Google: {error}";
                return RedirectToPage("./Login");
            }

            if (string.IsNullOrEmpty(code))
            {
                TempData["ErrorMessage"] = "Không nhận được mã xác thực từ Google";
                return RedirectToPage("./Login");
            }

            try
            {
                // Đổi code lấy access token
                var tokenResponse = await ExchangeCodeForTokenAsync(code);
                if (tokenResponse == null)
                {
                    TempData["ErrorMessage"] = "Không thể lấy token từ Google";
                    return RedirectToPage("./Login");
                }

                // Lấy thông tin người dùng từ Google
                var userInfo = await GetGoogleUserInfoAsync(tokenResponse.AccessToken);
                if (userInfo == null)
                {
                    TempData["ErrorMessage"] = "Không thể lấy thông tin người dùng từ Google";
                    return RedirectToPage("./Login");
                }

                // Đăng nhập với thông tin từ Google
                var result = await _authService.GoogleLoginAsync(tokenResponse.IdToken);
                if (result == null || !result.IsSuccess)
                {
                    TempData["ErrorMessage"] = result?.Message ?? "Đăng nhập với Google không thành công";
                    return RedirectToPage("./Login");
                }

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xử lý đăng nhập với Google: {ex.Message}";
                return RedirectToPage("./Login");
            }
        }

        private async Task<GoogleTokenResponse> ExchangeCodeForTokenAsync(string code)
        {
            var client = _httpClientFactory.CreateClient();
            var redirectUri = $"{Request.Scheme}://{Request.Host}/Account/GoogleCallback";

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "code", code },
                { "client_id", _configuration["GoogleAuth:ClientId"] },
                { "client_secret", _configuration["GoogleAuth:ClientSecret"] },
                { "redirect_uri", redirectUri },
                { "grant_type", "authorization_code" }
            });

            var response = await client.PostAsync("https://oauth2.googleapis.com/token", content);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<GoogleTokenResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        private async Task<GoogleUserInfoResponse> GetGoogleUserInfoAsync(string accessToken)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync("https://www.googleapis.com/oauth2/v2/userinfo");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<GoogleUserInfoResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        private class GoogleTokenResponse
        {
            public string AccessToken { get; set; }
            public string IdToken { get; set; }
            public int ExpiresIn { get; set; }
            public string RefreshToken { get; set; }
            public string TokenType { get; set; }
        }

        private class GoogleUserInfoResponse
        {
            public string Id { get; set; }
            public string Email { get; set; }
            public bool VerifiedEmail { get; set; }
            public string Name { get; set; }
            public string GivenName { get; set; }
            public string FamilyName { get; set; }
            public string Picture { get; set; }
            public string Locale { get; set; }
        }
    }
} 