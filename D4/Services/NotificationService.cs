using Microsoft.AspNetCore.SignalR;
using ProofPocket.Hubs;

namespace ProofPocket.Services
{
    public class NotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(
            IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToUserAsync(
            string userId,
            string message)
        {
            await _hubContext.Clients
                .Group("User_" + userId)
                .SendAsync("ReceiveNotification", message);
        }

        public async Task SendToAdminsAsync(string message)
        {
            await _hubContext.Clients
                .Group("Admins")
                .SendAsync("ReceiveNotification", message);
        }
    }
}