using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Hub
{
    public class NameIdentitfierUserIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            return connection.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
