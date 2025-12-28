using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;

namespace FE_News_Project.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiProxyController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ApiProxyController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet("{*path}")]
        public async Task<IActionResult> ProxyGet(string path)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var token = HttpContext.Session.GetString("JWTToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                var response = await client.GetAsync($"{apiUrl}/api/{path}");
                var content = await response.Content.ReadAsStringAsync();
                
                Response.Headers.Append("Content-Type", "application/json; charset=utf-8");
                return Content(content, "application/json; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = $"Error proxying request: {ex.Message}" });
            }
        }

        [HttpPost("{*path}")]
        public async Task<IActionResult> ProxyPost(string path)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var token = HttpContext.Session.GetString("JWTToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                // Đọc body từ request
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{apiUrl}/api/{path}", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                Response.Headers.Append("Content-Type", "application/json; charset=utf-8");
                return Content(responseContent, "application/json; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = $"Error proxying request: {ex.Message}" });
            }
        }

        [HttpPut("{*path}")]
        public async Task<IActionResult> ProxyPut(string path)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var token = HttpContext.Session.GetString("JWTToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                // Đọc body từ request
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"{apiUrl}/api/{path}", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                Response.Headers.Append("Content-Type", "application/json; charset=utf-8");
                return Content(responseContent, "application/json; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = $"Error proxying request: {ex.Message}" });
            }
        }

        [HttpDelete("{*path}")]
        public async Task<IActionResult> ProxyDelete(string path)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _configuration["ApiSettings:BaseUrl"];
            var token = HttpContext.Session.GetString("JWTToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            try
            {
                var response = await client.DeleteAsync($"{apiUrl}/api/{path}");
                var content = await response.Content.ReadAsStringAsync();
                
                Response.Headers.Append("Content-Type", "application/json; charset=utf-8");
                return Content(content, "application/json; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = $"Error proxying request: {ex.Message}" });
            }
        }
    }
} 