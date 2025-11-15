using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Cms;
using Skill_Link__Final_Project_.DTOs.Notification;
using Skill_Link__Final_Project_.DTOs.UserFollow;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class UserFollowService : IUserFollowService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly INotificationService _notificationService;
        public UserFollowService(AppDbContext context,
                                 IHttpContextAccessor contextAccessor,
                                 INotificationService notificationService)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _notificationService = notificationService;
        }

        public async Task CreateAsync(string id)
        {
            var existUser = await _context.Users.FindAsync(id);
            if (existUser == null) throw new Exception("User notfound");
            var userId= _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            UserFollow userFollow = new()
            {
                FollowerId = userId,
                FollowedId = id,
            };
            NotificationCreateDto dto = new()
            {
                ReceiverId = id,
                SenderId = userId,
                Message = "Started following you",
                Type="Follow"
            };
              await _notificationService.Create(dto);
              await _context.UserFollows.AddAsync(userFollow);
              await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existFollow = await _context.UserFollows.FirstOrDefaultAsync(f=>f.FollowerId==userId && f.FollowedId==id);
            if (existFollow==null) throw new Exception("User Notfound");
            var existNotification = await _context.Notifications.FirstOrDefaultAsync(n=>n.AppUserId==id && n.SenderId==userId && n.Type=="Follow");
            _context.UserFollows.Remove(existFollow);
            await _context.SaveChangesAsync();
            await _notificationService.Delete(existNotification);
        }

        public async Task<IEnumerable<UserFollowDto>> GetAllByUserIdFollowers(string id)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existUser =await _context.Users.FindAsync(id);
            if (existUser == null) throw new Exception("User Notfound");
            var datas = await _context.UserFollows.Include(f => f.Follower).ThenInclude(f=>f.Following).Where(f => f.FollowedId == id).Select(m => new UserFollowDto
            {
                UserFullName = m.Follower.FullName,
                UserId = m.FollowerId,
                UserImg = m.Follower.ImageUrl,
                Specialization = m.Follower.Specialization.Name,
                IsMine = m.FollowerId == userId,
                IsFollow = m.Follower.Followers.Any(f => f.FollowerId == userId)
            }).ToListAsync();
            return datas;
        }

        public async Task<IEnumerable<UserFollowDto>> GetAllByUserIdFollowings(string id)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existUser = await _context.Users.FindAsync(id);
            if (existUser == null) throw new Exception("User Notfound");
            var datas = await _context.UserFollows.Include(f => f.Followed).ThenInclude(u=>u.Followers).Where(f => f.FollowerId == id).Select(m => new UserFollowDto
            {
                UserFullName = m.Followed.FullName,
                UserId = m.FollowedId,
                UserImg = m.Followed.ImageUrl,
                Specialization = m.Followed.Specialization.Name,
                IsMine = m.FollowedId == userId,
                IsFollow = m.Followed.Followers.Any(f => f.FollowerId == userId)

            }).ToListAsync();
            return datas;
        }

        public async Task<IEnumerable<UserFollowDto>> GetAllMyFollowers()
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var datas = await _context.UserFollows.Include(f => f.Follower).Where(f => f.FollowedId == userId).Select(m => new UserFollowDto
            {
                UserFullName = m.Follower.FullName,
                UserId = m.FollowerId,
                UserImg = m.Follower.ImageUrl,
                Specialization=m.Follower.Specialization.Name,
                IsMine = m.FollowerId == userId,
                IsFollow = m.Follower.Followers.Any(f => f.FollowerId == userId)
            }).ToListAsync();
            return datas;
        }

        public async Task<IEnumerable<UserFollowDto>> GetAllMyFollowing()
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var datas = await _context.UserFollows.Include(f => f.Followed).Where(f => f.FollowerId == userId).Select(m => new UserFollowDto
            {
                UserFullName = m.Followed.FullName,
                UserId = m.FollowedId,
                UserImg = m.Followed.ImageUrl,
                Specialization = m.Followed.Specialization.Name,
                IsMine = m.FollowedId == userId,
                IsFollow = m.Followed.Followers.Any(f => f.FollowerId == userId)

            }).ToListAsync();
            return datas;
        }
    }
}
