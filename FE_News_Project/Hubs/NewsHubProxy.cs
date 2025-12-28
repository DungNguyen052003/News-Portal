using Microsoft.AspNetCore.SignalR;

namespace FE_News_Project.Hubs
{
    public class NewsHubProxy : Hub
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NewsHubProxy(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task JoinPostGroup(int postId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"post_{postId}");
        }

        public async Task LeavePostGroup(int postId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"post_{postId}");
        }
    }
} 