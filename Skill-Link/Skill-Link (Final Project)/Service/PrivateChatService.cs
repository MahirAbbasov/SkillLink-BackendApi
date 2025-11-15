using Amazon.Runtime.Telemetry;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Skill_Link__Final_Project_.DTOs.PrivateChat;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class PrivateChatService : IPrivateChatService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IHubContext<ChatHub> _hubContext;
        public PrivateChatService(IHttpContextAccessor contextAccessor,
                           AppDbContext context,
                           IHubContext<ChatHub> hubContext)
        {
            _contextAccessor = contextAccessor;
            _context = context;
            _hubContext = hubContext;
        }
        public async Task<int> Create(PrivateChatCreateDto dto)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existUser = await _context.Users.FindAsync(dto.ReceiverId);
            var sender = await _context.Users.FindAsync(userId);
            if (existUser == null || sender==null) throw new Exception("User not found");
            var follow1 = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == userId && f.FollowedId == dto.ReceiverId);

            var follow2 = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == dto.ReceiverId && f.FollowedId == userId);

            bool isMutualFollow = follow1 && follow2;
            if (!isMutualFollow) throw new Exception("You can't write messages anymore");
            var chat = new PrivateChat
            {
                SenderId = userId,
                Message = dto.Message,
                ReceiverId = dto.ReceiverId,
            };

            await _context.PrivateChats.AddAsync(chat);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.User(dto.ReceiverId)
            .SendAsync("ReceiveMessage", new
            {
                Id = chat.Id,
                Message = chat.Message,
                FromMe = chat.ReceiverId == userId,
                CreatedDate = chat.CreatedDate.ToString(),
                ReceiverId = chat.ReceiverId,
                SenderId = userId,
                senderFullName=sender.FullName,
            });
           
            return chat.Id;


        }

        public async Task Delete(int id)
        {
            var existData = await _context.PrivateChats.FindAsync(id);
            if (existData == null) throw new Exception("Message notfound");
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId!=existData.SenderId) throw new Exception("You can only delete your own messages.");
            _context.PrivateChats.Remove(existData);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.Users(existData.ReceiverId,userId).SendAsync("DeleteMessage", id);
        }


        public async Task<IEnumerable<PrivateChatDto>> GetAllMessageWithUser(string id)
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var messages = await _context.PrivateChats
                .Where(c =>
                    (c.SenderId == userId && c.ReceiverId == id) ||
                    (c.SenderId == id && c.ReceiverId == userId))
                .OrderBy(c => c.CreatedDate)
                .Select(c => new PrivateChatDto
                {
                    Id = c.Id,
                    Message = c.Message,
                    FromMe = c.SenderId == userId,
                    CreatedDate = c.CreatedDate.ToString(),
                    ReceiverId = c.ReceiverId,
                    SenderId = userId

                })
                .ToListAsync();

            return messages;
        }

        public async Task<IEnumerable<ExistUserDto>> GetExistUsers()
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var followingIds = await _context.UserFollows
                  .Where(f => f.FollowerId == userId)
                  .Select(f => f.FollowedId)
                  .ToListAsync();

            var followerIds = await _context.UserFollows
                .Where(f => f.FollowedId == userId)
                .Select(f => f.FollowerId)
                .ToListAsync();

            var chatUserIds = followingIds.Intersect(followerIds).ToList();

                  var users = await _context.Users
                    .Where(u => chatUserIds.Contains(u.Id))
                    .Select(u => new ExistUserDto
                    {
                       Id=u.Id,
                       Fullaname=u.FullName,
                       ImgUrl=u.ImageUrl

                    }).ToListAsync();
            return users;
        }

        public async Task Update(int id, PrivateChatUpdateDto dto)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existData=await _context.PrivateChats.FindAsync(id);
            if (existData == null) throw new Exception("Message notfound");
            if (existData.SenderId != userId) throw new Exception("You are not allow to update this message.");
            existData.Message=dto.Message;
            await _context.SaveChangesAsync();
            await _hubContext.Clients.Users(existData.ReceiverId,userId).SendAsync("UpdateMessage", new {Id=existData.Id,Message=dto.Message});
        }

    }
}
