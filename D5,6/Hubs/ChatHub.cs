using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProofPocket.Hubs
{
    // SignalR automatically negotiates WebSockets, Server-Sent Events or Long Polling.
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task SendMessage(string message)
        {
            var cleanMessage = (message ?? string.Empty).Trim();
            if (cleanMessage.Length == 0 || cleanMessage.Length > 500)
                return;

            var sender = Context.User?.Identity?.Name ?? "Member";
            await Clients.All.SendAsync("ReceiveChatMessage", sender, cleanMessage);
        }
    }
}
