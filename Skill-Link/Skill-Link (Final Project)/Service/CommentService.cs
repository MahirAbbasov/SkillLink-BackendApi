using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Service.DTOs.Comment;
using Skill_Link__Final_Project_.DTOs.Comment;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IHubContext<CommentHub> _hubContext;
        public CommentService(AppDbContext context,
                              IHttpContextAccessor contextAccessor,
                              IHubContext<CommentHub> hubContext)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _hubContext = hubContext;
        }
        public async Task CreateAsync(CommentCreateDto dto)
        {
            var existPost = await _context.Posts.FindAsync(dto.PostId);
            if (existPost == null) throw new Exception("Post notfound");
            var userId=_contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isReport=await _context.UserReports.AnyAsync(r=>r.Reporter.Id==existPost.AppUserId && r.ReportedUserId==userId);
            if (isReport) throw new Exception("Not allow");
            Comment newComment = new()
            {
                AppUserId = userId,
                Message = dto.Text,
                PostId = dto.PostId,
            };
            await _context.Comments.AddAsync(newComment);
            await _context.SaveChangesAsync();
            var commentWithIncludes = await _context.Comments
            .Include(c => c.AppUser)
            .Include(c => c.Likes)
            .FirstOrDefaultAsync(c => c.Id == newComment.Id);

            if (commentWithIncludes == null) throw new Exception("Comment creation failed");

            CommentDto newCommentDto = new()
            {
                Id = commentWithIncludes.Id,
                CommentText = commentWithIncludes.Message,
                UserId = userId,
                UserFullName = commentWithIncludes.AppUser.FullName,
                PostId= commentWithIncludes.PostId,
                UserImg = commentWithIncludes.AppUser.ImageUrl,
                CreatedDate = commentWithIncludes.CreatedDate.ToString("g"),
                LikeCount = commentWithIncludes.Likes.Count(),
                IsLiked = commentWithIncludes.Likes.Any(l => l.AppUserId == userId),
                IsPostOwner = existPost.AppUserId == userId
            };
            await _hubContext.Clients.Group(dto.PostId.ToString()).SendAsync("ReceiveComment",newCommentDto);
        }

        public async Task DeleteAsync(int id)
        {
             var existdata = await _context.Comments.FindAsync(id);
             if (existdata == null) throw new Exception("Comment notfound");
             string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
             if (existdata.AppUserId != userId) throw new Exception("You can't delete it");
             _context.Comments.Remove(existdata);
             await _context.SaveChangesAsync();
            await _hubContext.Clients.Group(existdata.PostId.ToString()).SendAsync("DeleteComment",id);
        }
        public async Task HiddenOrUnHidden(int id)
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var existComment = await _context.Comments
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existComment == null) throw new Exception("Comment not found");

            if (existComment.Post.AppUserId != userId)
                throw new Exception("You don't have permission");

            if (existComment.AppUserId == userId)
                throw new Exception("You cannot hide your own comment.");

            existComment.IsHidden = !existComment.IsHidden;
            await _context.SaveChangesAsync();

            await _hubContext.Clients.Group(existComment.PostId.ToString()).SendAsync("HiddenOrUnHidden", new
            {
                isHidden = existComment.IsHidden,
                commentId = id,
                userId = userId
            });
        }



        public async Task UpdateAsync(int id, CommentUpdateDto dto)
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existComment=await _context.Comments.FindAsync(id);
            if (existComment == null) throw new Exception("Comment notfound");
            var currentPost=await _context.Comments.AnyAsync(p=>p.PostId==dto.PostId && p.Id==id);
            if (!currentPost) throw new Exception("Post notfound");
            if(existComment.AppUserId!=userId) throw new Exception("You are not allow to update this comment");
            existComment.Message=dto.NewText;
            await _context.SaveChangesAsync();
            await _hubContext.Clients.Group(existComment.PostId.ToString()).SendAsync("UpdateComment", new { 
                Id=id,
                Text=dto.NewText
            });
        }
    }
}
