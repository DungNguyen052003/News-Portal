using FE_News_Project.Models;
using FE_News_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE_News_Project.Pages.Posts
{
    public class DetailsModel : PageModel
    {
        private readonly PostService _postService;
        private readonly PostLikeService _postLikeService;
        private readonly CommentService _commentService;

        public Models.PostViewModel? Post { get; set; }
        public bool IsLiked { get; set; }
        public string Token { get; set; } = string.Empty;
        public List<string> UserRoles { get; set; } = new List<string>();
        public AuthService AuthService { get; }
        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
        public List<CommentDto> RootComments { get; set; } = new List<CommentDto>();

        public DetailsModel(
            PostService postService,
            AuthService authService,
            PostLikeService postLikeService,
            CommentService commentService)
        {
            _postService = postService;
            AuthService = authService;
            _postLikeService = postLikeService;
            _commentService = commentService;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Lấy token từ session nếu đã đăng nhập
            if (AuthService.IsAuthenticated())
            {
                Token = HttpContext.Session.GetString("JWTToken") ?? string.Empty;
                
                // Lấy danh sách roles từ session
                var rolesString = HttpContext.Session.GetString("UserRoles");
                if (!string.IsNullOrEmpty(rolesString))
                {
                    UserRoles = rolesString.Split(',').ToList();
                }
                
                // Debug info
                Console.WriteLine($"User authenticated: {AuthService.IsAuthenticated()}");
                Console.WriteLine($"CurrentUserId: {AuthService.GetCurrentUserId()}");
                Console.WriteLine($"Roles: {string.Join(", ", UserRoles)}");
            }

            // Chuyển đổi id từ string sang int
            if (int.TryParse(id, out int postId))
            {
                Post = await _postService.GetPostByIdAsync(postId);
                
                // Kiểm tra xem người dùng đã like bài viết chưa
                if (AuthService.IsAuthenticated() && !string.IsNullOrEmpty(Token))
                {
                    IsLiked = await _postLikeService.HasUserLikedPostAsync(postId, Token);
                }
                
                // Tải bình luận cho bài viết
                await LoadCommentsAsync(postId);
            }
            else
            {
                // Nếu không thể chuyển đổi, có thể đây là id cũ dạng string
                return NotFound("Định dạng ID không hợp lệ");
            }
            
            if (Post == null)
            {
                return NotFound();
            }

            // Đảm bảo Id được gán giá trị từ PostId
            if (string.IsNullOrEmpty(Post.Id))
            {
                Post.Id = Post.PostId.ToString();
            }
            
            // Truyền PostAuthorId cho partial view
            HttpContext.Items["PostAuthorId"] = Post.AuthorId;
            
            // Đảm bảo ImageUrls được khởi tạo
            if (Post.ImageUrls == null)
            {
                Post.ImageUrls = new List<string>();
                
                // Nếu có Images, chuyển đổi sang ImageUrls
                if (Post.Images != null && Post.Images.Any())
                {
                    Post.ImageUrls = Post.Images.Select(img => img.ImageUrl).ToList();
                }
                // Nếu có DefaultImage, thêm vào ImageUrls
                else if (Post.DefaultImage != null)
                {
                    Post.ImageUrls.Add(Post.DefaultImage.ImageUrl);
                }
            }

            return Page();
        }
        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!AuthService.IsAuthenticated())
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                // Read directly from form data để preserve UTF-8 encoding
                var postId = Request.Form["PostId"].ToString();
                var content = Request.Form["Content"].ToString();
                var parentCommentId = Request.Form["ParentCommentId"].ToString();

                Console.WriteLine($"=== FORM DATA DEBUG ===");
                Console.WriteLine($"PostId: {postId}");
                Console.WriteLine($"Content: {content}");
                Console.WriteLine($"ParentCommentId: {parentCommentId}");
                Console.WriteLine($"Content encoding: {System.Text.Encoding.UTF8.GetBytes(content ?? "").Length} bytes");

                if (string.IsNullOrWhiteSpace(postId) || string.IsNullOrWhiteSpace(content))
                {
                    return new JsonResult(new { isSuccess = false, message = "Vui lòng nhập nội dung bình luận!" });
                }

                if (!int.TryParse(postId, out int postIdInt))
                {
                    return new JsonResult(new { isSuccess = false, message = "ID bài viết không hợp lệ!" });
                }

                int? parentCommentIdInt = null;
                if (!string.IsNullOrWhiteSpace(parentCommentId) && int.TryParse(parentCommentId, out int tempParentId))
                {
                    parentCommentIdInt = tempParentId;
                }

                var token = HttpContext.Session.GetString("JWTToken");
                if (string.IsNullOrEmpty(token))
                {
                    return new JsonResult(new { isSuccess = false, message = "Bạn cần đăng nhập để bình luận!" });
                }

                var response = await _commentService.CreateCommentAsync(new FE_News_Project.Services.CreateCommentDto 
                { 
                    PostId = postIdInt, 
                    Content = content.Trim(),
                    ParentCommentId = parentCommentIdInt 
                }, token);

                if (response != null && response.IsSuccess)
                {
                    return new JsonResult(new { isSuccess = true, message = "Bình luận đã được đăng thành công!" });
                }
                else
                {
                    return new JsonResult(new { isSuccess = false, message = response?.Message ?? "Đã xảy ra lỗi khi đăng bình luận." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== COMMENT ERROR ===");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return new JsonResult(new { isSuccess = false, message = "Đã xảy ra lỗi khi đăng bình luận." });
            }
        }
        
        private async Task LoadCommentsAsync(int postId)
        {
            try
            {
                var response = await _commentService.GetCommentsByPostIdAsync(postId);
                
                if (response != null && response.IsSuccess && response.Comments != null)
                {
                    // Backend đã trả về comments với replies được gán đúng
                    Comments = response.Comments;
                    RootComments = response.Comments; // Comments từ backend đã là root comments
                }
                else
                {
                    Console.WriteLine("Failed to load comments or no comments available");
                    Comments = new List<CommentDto>();
                    RootComments = new List<CommentDto>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading comments: {ex.Message}");
                Comments = new List<CommentDto>();
                RootComments = new List<CommentDto>();
            }
        }

        public async Task<IActionResult> OnPostDeleteCommentAsync()
        {
            if (!AuthService.IsAuthenticated())
            {
                return new JsonResult(new { isSuccess = false, message = "Bạn cần đăng nhập để xóa bình luận!" });
            }

            try
            {
                // Thử đọc từ Form trước, sau đó từ Query
                var commentId = Request.Form["CommentId"].ToString();
                if (string.IsNullOrWhiteSpace(commentId))
                {
                    commentId = Request.Query["CommentId"].ToString();
                }
                
                Console.WriteLine($"Delete comment - CommentId received: '{commentId}'");
                
                if (string.IsNullOrWhiteSpace(commentId) || !int.TryParse(commentId, out int commentIdInt))
                {
                    Console.WriteLine($"Invalid CommentId: '{commentId}'");
                    return new JsonResult(new { isSuccess = false, message = "ID bình luận không hợp lệ!" });
                }

                var token = HttpContext.Session.GetString("JWTToken");
                if (string.IsNullOrEmpty(token))
                {
                    return new JsonResult(new { isSuccess = false, message = "Bạn cần đăng nhập để xóa bình luận!" });
                }

                Console.WriteLine($"Calling DeleteCommentAsync with CommentId: {commentIdInt}");
                var response = await _commentService.DeleteCommentAsync(commentIdInt, token);

                if (response != null && response.IsSuccess)
                {
                    Console.WriteLine($"Comment {commentIdInt} deleted successfully");
                    return new JsonResult(new { isSuccess = true, message = "Bình luận đã được xóa thành công!" });
                }
                else
                {
                    Console.WriteLine($"Delete comment failed: {response?.Message}");
                    return new JsonResult(new { isSuccess = false, message = response?.Message ?? "Đã xảy ra lỗi khi xóa bình luận." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting comment: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return new JsonResult(new { isSuccess = false, message = "Đã xảy ra lỗi khi xóa bình luận." });
            }
        }

        public async Task<IActionResult> OnPostUpdateCommentAsync()
        {
            if (!AuthService.IsAuthenticated())
            {
                return new JsonResult(new { isSuccess = false, message = "Bạn cần đăng nhập để cập nhật bình luận!" });
            }

            try
            {
                var commentId = Request.Form["CommentId"].ToString();
                var content = Request.Form["Content"].ToString();
                
                if (string.IsNullOrWhiteSpace(commentId) || !int.TryParse(commentId, out int commentIdInt))
                {
                    return new JsonResult(new { isSuccess = false, message = "ID bình luận không hợp lệ!" });
                }

                if (string.IsNullOrWhiteSpace(content))
                {
                    return new JsonResult(new { isSuccess = false, message = "Vui lòng nhập nội dung bình luận!" });
                }

                var token = HttpContext.Session.GetString("JWTToken");
                if (string.IsNullOrEmpty(token))
                {
                    return new JsonResult(new { isSuccess = false, message = "Bạn cần đăng nhập để cập nhật bình luận!" });
                }

                var response = await _commentService.UpdateCommentAsync(commentIdInt, new FE_News_Project.Services.UpdateCommentDto 
                { 
                    Content = content.Trim() 
                }, token);

                if (response != null && response.IsSuccess)
                {
                    return new JsonResult(new { isSuccess = true, message = "Bình luận đã được cập nhật thành công!" });
                }
                else
                {
                    return new JsonResult(new { isSuccess = false, message = response?.Message ?? "Đã xảy ra lỗi khi cập nhật bình luận." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating comment: {ex.Message}");
                return new JsonResult(new { isSuccess = false, message = "Đã xảy ra lỗi khi cập nhật bình luận." });
            }
        }
    }
} 