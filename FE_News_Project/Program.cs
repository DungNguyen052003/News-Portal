using FE_News_Project.Hubs;
using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

// Cấu hình JSON để xử lý đúng ký tự Unicode
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All);
    });

// Add SignalR
builder.Services.AddSignalR();

// Add HttpClient
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("APIClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Add HttpContextAccessor để truy cập Session
builder.Services.AddHttpContextAccessor();

// Add session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cấu hình Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Add services
builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<TagService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<PostLikeService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Thêm endpoint API cho chức năng like
app.MapPost("/api/PostLike/toggle", async (HttpContext context, [FromBody] PostLikeRequest request, PostLikeService postLikeService) =>
{
    var token = context.Session.GetString("JWTToken");
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    var result = await postLikeService.ToggleLikeAsync(request.PostId, token);
    if (result == null)
    {
        return Results.BadRequest(new { isSuccess = false, message = "Không thể thực hiện thao tác like" });
    }

    return Results.Ok(new { 
        isSuccess = result.IsSuccess, 
        isLiked = result.IsLiked, 
        totalLikes = result.TotalLikes,
        message = result.Message
    });
});

// Thêm endpoint API cho chức năng comment
app.MapPost("/api/comment", async (HttpContext context, [FromBody] CommentRequest request, ApiService apiService) =>
{
    var token = context.Session.GetString("JWTToken");
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var response = await apiService.PostAsync<ApiResponse>("api/Comment", new
        {
            PostId = request.PostId,
            ParentCommentId = request.ParentCommentId,
            Content = request.Content
        });

        if (response == null || !response.IsSuccess)
        {
            return Results.BadRequest(new { 
                isSuccess = false, 
                message = response?.Message ?? "Không thể thêm bình luận"
            });
        }

        return Results.Ok(new { isSuccess = true, data = response.Data });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { isSuccess = false, message = ex.Message });
    }
});

// Lấy comments của một bài viết
app.MapGet("/api/comment/post/{postId}", async (int postId, ApiService apiService) =>
{
    try
    {
        var response = await apiService.GetAsync<ApiResponse>($"api/Comment/post/{postId}");
        
        if (response == null || !response.IsSuccess)
        {
            return Results.BadRequest(new { 
                isSuccess = false, 
                message = response?.Message ?? "Không thể lấy bình luận"
            });
        }

        // Trả về đúng định dạng mà frontend đang mong đợi
        return Results.Ok(response); // Trả về nguyên response từ API
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { isSuccess = false, message = ex.Message });
    }
});

// Cập nhật comment
app.MapPut("/api/comment/{commentId}", async (HttpContext context, int commentId, [FromBody] CommentUpdateRequest request, ApiService apiService) =>
{
    var token = context.Session.GetString("JWTToken");
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var response = await apiService.PutAsync<ApiResponse>($"api/Comment/{commentId}", new
        {
            Content = request.Content
        });

        if (response == null || !response.IsSuccess)
        {
            return Results.BadRequest(new { 
                isSuccess = false, 
                message = response?.Message ?? "Không thể cập nhật bình luận"
            });
        }

        return Results.Ok(new { isSuccess = true, data = response.Data });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { isSuccess = false, message = ex.Message });
    }
});

// Xóa comment
app.MapDelete("/api/comment/{commentId}", async (HttpContext context, int commentId, ApiService apiService) =>
{
    var token = context.Session.GetString("JWTToken");
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var response = await apiService.DeleteAsync<ApiResponse>($"api/Comment/{commentId}");

        if (response == null || !response.IsSuccess)
        {
            return Results.BadRequest(new { 
                isSuccess = false, 
                message = response?.Message ?? "Không thể xóa bình luận"
            });
        }

        return Results.Ok(new { isSuccess = true });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { isSuccess = false, message = ex.Message });
    }
});

app.MapRazorPages();
app.MapControllers(); // Map controllers
app.MapHub<NewsHubProxy>("/hubs/news"); // Map SignalR hub

app.Run();

public class PostLikeRequest
{
    public int PostId { get; set; }
}

public class CommentRequest
{
    public int PostId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class CommentUpdateRequest
{
    public string Content { get; set; } = string.Empty;
}
