using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Skill_Link__Final_Project_.DTOs.Like;
using Skill_Link__Final_Project_.DTOs.Notification;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class LikeService : ILikeService
    {
        private readonly AppDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IHttpContextAccessor _contextAccessor;
        public LikeService(IHttpContextAccessor contextAccessor,
                           AppDbContext context,
                           INotificationService notificationService,
                           INotificationService notification)
        {
            _contextAccessor = contextAccessor;
            _context = context;
            _notificationService = notificationService;
        }

        public async Task CreateCommentLikeAsync(int commentId)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existComment =await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (existComment == null) throw new Exception("Comment notfound");
            var existCommentLike=await _context.Likes.FirstOrDefaultAsync(c => c.CommentId == commentId && c.AppUserId==userId);
            if (existCommentLike != null) throw new Exception("You can't like more than once");
            Like newLike = new()
            {
                AppUserId = userId,
                CommentId = commentId,
            };
            if (existComment.AppUserId!=userId)
            {
                NotificationCreateDto dto = new()
                {
                    SenderId = userId,
                    ReceiverId = existComment.AppUserId,
                    Type = "Like",
                    Message = "Liked your comment",
                    CommentId = commentId,
                    PostId = existComment.PostId
                };
                await _notificationService.Create(dto);
            }
           
            await _context.Likes.AddAsync(newLike);
            await _context.SaveChangesAsync();
            
        }

        public async Task CreatePostLikeAsync(int postId)
        {
            var userId=_contextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existPost=await _context.Posts.FirstOrDefaultAsync(p=>p.Id==postId);
            if (existPost == null) throw new Exception("Post notfound");
            var existLike = await _context.Likes.FirstOrDefaultAsync(l=>l.PostId==postId && l.AppUserId==userId);
            if (existLike != null) throw new Exception("You can't like more than once");
            Like newLike = new Like()
            {
                AppUserId=userId,
                PostId=postId,
            };
            NotificationCreateDto dto = new()
            {
                SenderId = userId,
                ReceiverId = existPost.AppUserId,
                Type="Like",
                Message= "Liked your post",
                PostId = postId,
            };
            if(existPost.AppUserId!=userId)
            {
                await _notificationService.Create(dto);
            }
            await _context.Likes.AddAsync(newLike);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCommentLikeAsync(int commentId)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existComment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (existComment == null) throw new Exception("Comment notfound");
            var existCommentLike = await _context.Likes.FirstOrDefaultAsync(c => c.CommentId == commentId && c.AppUserId == userId);
            if (existCommentLike == null) throw new Exception("Like not found");
            _context.Likes.Remove(existCommentLike);
            await _context.SaveChangesAsync();
            var existNotification = await _context.Notifications.FirstOrDefaultAsync(n=>n.CommentId==commentId && n.SenderId==userId && n.Type=="Like");
            if (existNotification is not null)
            {
                await _notificationService.Delete(existNotification);
            }
            
        }

        public async Task DeletePostLikeAsync(int postId)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existPost = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId);
            if (existPost == null) throw new Exception("Post notfound");
            var existLike = await _context.Likes.FirstOrDefaultAsync(m=>m.PostId==postId && m.AppUserId==userId);
            if (existLike == null) throw new Exception("NotFound");
            var existNotification = await _context.Notifications.FirstOrDefaultAsync(n=>n.PostId==postId && n.SenderId==userId && n.CommentId==null);
            _context.Likes.Remove(existLike);
            await _context.SaveChangesAsync();
            if (existPost.AppUserId!=userId)
            {
                await _notificationService.Delete(existNotification);
            }
        }

        public async Task<IEnumerable<LikeDto>> GetAllLiker(int postId)
        {
            var existPost=await _context.Posts.FindAsync(postId);
            if (existPost == null) throw new Exception("Post notfound");
            var likers=await _context.Likes.Include(u=>u.AppUser).Where(p=>p.PostId==postId).Select(l=>new LikeDto
            {
                UserId=l.AppUserId,
                UserImage=l.AppUser.ImageUrl,
                UserName=l.AppUser.FullName,
                CreatedDate=l.CreatedDate.ToString("g")

            }).ToListAsync();
            return likers;
        }

        public async Task<IEnumerable<CommentLikersDto>> GetAllLikerByCommentId(int commentId)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existComment=await _context.Comments.FirstOrDefaultAsync(c=>c.Id==commentId);
            if (existComment == null) throw new Exception("Comment notfound");
            if (userId != existComment.AppUserId) throw new Exception("You don't have permission");
            var likers = await _context.Likes.Include(c => c.AppUser).Where(l => l.CommentId == commentId).Select(ld => new CommentLikersDto
            {
                UserId = ld.AppUserId,
                UserImg = ld.AppUser.ImageUrl,
                UserFullName = ld.AppUser.FullName,
                Specialization = ld.AppUser.Specialization.Name,
            }).ToListAsync();
            return likers;
            
        }

        public async Task<IEnumerable<LikeDto>> GetAllLikersByPostId(int postId)
        {
            var existPost = await _context.Posts.FindAsync(postId);
            if (existPost == null) throw new Exception("Post notfound");
            var likers = await _context.Likes.Include(l => l.AppUser).Where(l => l.PostId == postId).Select(l => new LikeDto
            {
                UserId = l.AppUserId,
                UserImage = l.AppUser.ImageUrl,
                UserName = l.AppUser.FullName,
                CreatedDate = l.CreatedDate.ToString("g")
            }).ToListAsync();
            return likers ;
        }
    }
}
