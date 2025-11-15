using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Skill_Link__Final_Project_.DTOs.Notification;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IHubContext<NotificationHub> _hubContext;
        public NotificationService(AppDbContext context,
                                   IHttpContextAccessor contextAccessor,
                                   IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _hubContext = hubContext;
        }

        public async Task Create(NotificationCreateDto dto)
        {
            Notification notification = new()
            {
               AppUserId=dto.ReceiverId,
               SenderId=dto.SenderId,
               Message=dto.Message,
               Type=dto.Type,
               PostId=dto.PostId,
               CommentId=dto.CommentId
            };
            var user = await _context.Users.FindAsync(dto.SenderId);
            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();

           if (user.Id != dto.ReceiverId)
            {

                await _hubContext.Clients.User(dto.ReceiverId).SendAsync("ReceiveNotification", new
                {
                    message = dto.Message,
                    FullName = user.FullName,
                    userImg = user.ImageUrl
                });
            }
        }

        public async Task Delete(Notification data)
        {
            if (data == null) throw new Exception("Notification notfound");
                _context.Notifications.Remove(data);
                await _context.SaveChangesAsync();
           
        }

        public async Task<IEnumerable<NotificationDto>> GetAll()
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var datas = await _context.Notifications.Include(u=>u.Sender).Where(n=>n.AppUserId==userId).OrderByDescending(n => n.CreatedDate).Select(n=>new NotificationDto
            {
                Id=n.Id,
                Message= n.Message,
                UserId=n.SenderId,
                UserFullName=n.Sender.FullName,
                UserImg=n.Sender.ImageUrl,
                Type=n.Type,
                ActionDate=n.CreatedDate.ToString("d"),
                PostId=n.PostId,
                CommentId=n.CommentId

            }).ToListAsync();
            return datas;
        }
    }
}
