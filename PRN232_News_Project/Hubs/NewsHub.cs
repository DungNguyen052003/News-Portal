using Microsoft.AspNetCore.SignalR;
using PRN232_News_Project.DTOs;

namespace PRN232_News_Project.Hubs
{
    public class NewsHub : Hub
    {
        public async Task JoinPostGroup(int postId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"post_{postId}");
        }

        public async Task LeavePostGroup(int postId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"post_{postId}");
        }

        public async Task NotifyNewComment(CommentDTO comment)
        {
            await Clients.Group($"post_{comment.PostId}").SendAsync("ReceiveComment", comment);
        }

        public async Task NotifyCommentUpdated(CommentDTO comment)
        {
            await Clients.Group($"post_{comment.PostId}").SendAsync("UpdateComment", comment);
        }

        public async Task NotifyCommentDeleted(int postId, int commentId)
        {
            await Clients.Group($"post_{postId}").SendAsync("DeleteComment", commentId);
        }

        public async Task NotifyLikeUpdated(int postId, int totalLikes, bool isLiked)
        {
            await Clients.Group($"post_{postId}").SendAsync("UpdateLikes", new { postId, totalLikes, isLiked });
        }
    }
} 