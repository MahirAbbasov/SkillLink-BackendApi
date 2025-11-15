using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Skill_Link__Final_Project_Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            await Clients.User(receiverId).SendAsync("ReceiveMessage", new
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Message = message,
                Timestamp = DateTime.UtcNow
            });

            await Clients.User(senderId).SendAsync("ReceiveMessage", new
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Message = message,
                Timestamp = DateTime.UtcNow
            });
        }
        public async Task DeleteMessage(int id,string receiverId)
        {
            await Clients.User(receiverId).SendAsync("DeleteMessage", id);
        }
    }

}



