using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FE_News_Project.Services
{
    public class ApiService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _baseUrl;

        public ApiService(IHttpClientFactory clientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _clientFactory = clientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _baseUrl = _configuration["ApiSettings:BaseUrl"];
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            var client = CreateClient();
            
            // Đảm bảo URL là tuyệt đối
            var absoluteUrl = EnsureAbsoluteUrl(url);
            Console.WriteLine($"Sending GET request to: {absoluteUrl}");
            
            var response = await client.GetAsync(absoluteUrl);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            else
            {
                Console.WriteLine($"Request failed with status: {response.StatusCode}, URL: {absoluteUrl}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response content: {content}");
            }

            return default;
        }

        public async Task<T?> GetAsync<T>(string url, Dictionary<string, string> queryParams)
        {
            if (queryParams != null && queryParams.Count > 0)
            {
                var queryString = string.Join("&", queryParams.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
                url = $"{url}?{queryString}";
            }

            return await GetAsync<T>(url);
        }

        public async Task<T?> PostAsync<T>(string url, object data)
        {
            var client = CreateClient();
            
            // Đảm bảo URL là tuyệt đối
            var absoluteUrl = EnsureAbsoluteUrl(url);
            Console.WriteLine($"Sending POST request to: {absoluteUrl}");
            
            try
            {
                // Sử dụng System.Text.Json để xử lý đúng ký tự UTF-8
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
                };
                
                var json = System.Text.Json.JsonSerializer.Serialize(data, options);
                var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
                
                // Log request body để debug
                Console.WriteLine($"Request body: {await jsonContent.ReadAsStringAsync()}");
                
                var response = await client.PostAsync(absoluteUrl, jsonContent);
                var content = await response.Content.ReadAsStringAsync();
                
                // Log response để debug
                Console.WriteLine($"Response status: {response.StatusCode}, Content: {content}");

                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<T>(content);
                }
                else
                {
                    Console.WriteLine($"Request failed with status: {response.StatusCode}, URL: {absoluteUrl}");
                    
                    // Nếu response là 400 Bad Request và content có format giống ApiResponse, thử parse nó
                    if ((int)response.StatusCode == 400 || (int)response.StatusCode == 409)
                    {
                        try
                        {
                            // Thử parse response content như một ApiResponse
                            var errorResponse = JsonConvert.DeserializeObject<T>(content);
                            if (errorResponse != null)
                            {
                                return errorResponse;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error parsing error response: {ex.Message}");
                        }
                    }
                    
                    // Return một response lỗi mặc định nếu không parse được
                    if (typeof(T).Name.Contains("ApiResponse"))
                    {
                        var errorObj = Activator.CreateInstance<T>();
                        if (errorObj != null)
                        {
                            var isSuccessProperty = typeof(T).GetProperty("IsSuccess");
                            var messageProperty = typeof(T).GetProperty("Message");
                            
                            isSuccessProperty?.SetValue(errorObj, false);
                            messageProperty?.SetValue(errorObj, $"Request failed with status: {response.StatusCode}");
                            
                            return errorObj;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in PostAsync: {ex.Message}");
            }

            return default;
        }

        public async Task<T?> PutAsync<T>(string url, object data)
        {
            var client = CreateClient();
            
            // Đảm bảo URL là tuyệt đối
            var absoluteUrl = EnsureAbsoluteUrl(url);
            Console.WriteLine($"Sending PUT request to: {absoluteUrl}");
            
            // Sử dụng System.Text.Json để xử lý đúng ký tự UTF-8
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
            };
            
            var json = System.Text.Json.JsonSerializer.Serialize(data, options);
            var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(absoluteUrl, jsonContent);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            else
            {
                Console.WriteLine($"Request failed with status: {response.StatusCode}, URL: {absoluteUrl}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response content: {content}");
            }

            return default;
        }

        public async Task<T?> PatchAsync<T>(string url, object? data = null)
        {
            var client = CreateClient();
            
            // Đảm bảo URL là tuyệt đối
            var absoluteUrl = EnsureAbsoluteUrl(url);
            Console.WriteLine($"Sending PATCH request to: {absoluteUrl}");
            
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), absoluteUrl);
            
            if (data != null)
            {
                // Sử dụng System.Text.Json để xử lý đúng ký tự UTF-8
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
                };
                
                var json = System.Text.Json.JsonSerializer.Serialize(data, options);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }
            
            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            else
            {
                Console.WriteLine($"Request failed with status: {response.StatusCode}, URL: {absoluteUrl}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response content: {content}");
            }

            return default;
        }

        public async Task<T?> DeleteAsync<T>(string url)
        {
            var client = CreateClient();
            
            // Đảm bảo URL là tuyệt đối
            var absoluteUrl = EnsureAbsoluteUrl(url);
            Console.WriteLine($"Sending DELETE request to: {absoluteUrl}");
            
            var response = await client.DeleteAsync(absoluteUrl);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            else
            {
                Console.WriteLine($"Request failed with status: {response.StatusCode}, URL: {absoluteUrl}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Response content: {content}");
            }

            return default;
        }

        private HttpClient CreateClient()
        {
            var client = _clientFactory.CreateClient();
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                Console.WriteLine("Added JWT token to request headers");
            }
            else
            {
                Console.WriteLine("No JWT token found in session");
            }

            return client;
        }
        
        private string EnsureAbsoluteUrl(string url)
        {
            // Nếu URL đã là tuyệt đối, trả về nguyên vẹn
            if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
            {
                Console.WriteLine($"URL is already absolute: {url}");
                return url;
            }
            
            // Nếu URL bắt đầu bằng "http://" hoặc "https://", cũng trả về nguyên vẹn
            if (url.StartsWith("http://") || url.StartsWith("https://"))
            {
                Console.WriteLine($"URL starts with http:// or https://: {url}");
                return url;
            }
            
            // Loại bỏ dấu / đầu tiên nếu có
            if (url.StartsWith("/"))
            {
                url = url.Substring(1);
                Console.WriteLine($"Removed leading slash: {url}");
            }
            
            // Đảm bảo baseUrl không kết thúc bằng /
            var baseUrl = _baseUrl;
            if (baseUrl.EndsWith("/"))
            {
                baseUrl = baseUrl.Substring(0, baseUrl.Length - 1);
                Console.WriteLine($"Removed trailing slash from baseUrl: {baseUrl}");
            }
            
            var result = $"{baseUrl}/{url}";
            Console.WriteLine($"Final absolute URL: {result}");
            return result;
        }
    }
} 