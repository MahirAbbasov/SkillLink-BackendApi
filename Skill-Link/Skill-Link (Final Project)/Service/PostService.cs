using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Service.DTOs.Comment;
using Skill_Link__Final_Project_.DTOs.Comment;
using Skill_Link__Final_Project_.DTOs.Post;
using Skill_Link__Final_Project_.Helper.Extension;
using Skill_Link__Final_Project_.Helper.Responses;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System.Diagnostics;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class PostService : IPostService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly S3Service _amazonS3;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<PostHub> _hubContext;
        public PostService(AppDbContext context,
                           IHttpContextAccessor contextAccessor,
                           S3Service amazonS3,
                           UserManager<AppUser> userManager,
                           IHubContext<PostHub> hubContext)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _amazonS3 = amazonS3;
            _userManager = userManager;
            _hubContext = hubContext;
        }
        public async Task CreateAsync(PostCreateDto data)
        {
            var allowedImageTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            var allowedVideoTypes = new[] { "video/mp4", "video/quicktime", "video/x-matroska" };

            var isImage = allowedImageTypes.Contains(data.MediaUrl.ContentType);
            var isVideo = allowedVideoTypes.Contains(data.MediaUrl.ContentType);
            if (!isImage && !isVideo)
                throw new ArgumentException("You can only upload an image or video file.");
            var contentType = data.MediaUrl.ContentType.ToLower();
            bool isVideoUrl = contentType.StartsWith("video/");
            if (isVideoUrl && !await data.MediaUrl.IsVideoDurationUnderAsync(60))
            {
                throw new Exception("Video cannot be longer than 1 minute.");
            }
            var category = await _context.Categories.FindAsync(data.CategoryId);
            if (category == null)
                throw new Exception("Category not found");
            if (data.SubCategoryId != null)
            {
                var subCategory = await _context.SubCategories.FindAsync(data.SubCategoryId);
                if (subCategory == null)
                    throw new Exception("SubCategory not found");
            }
                
               
            var userId=_contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var sw = Stopwatch.StartNew();
            var mediaUrl = await _amazonS3.UploadFileAsync(data.MediaUrl);
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);
            Post post = new Post()
            {
                CategoryId=data.CategoryId,
                SubCategoryId=data.SubCategoryId,
                AppUserId=userId,
                Title=data.Title,
                Description=data.Description,
                MediaUrl=mediaUrl,
                IsVideo=isVideoUrl,
            };
            await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
                string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var isAdmin = await _userManager.IsInRoleAsync(await _userManager.FindByIdAsync(userId),"Admin");
                var existPost = await _context.Posts.Include(p=>p.Likes).FirstOrDefaultAsync(p=>p.Id==id);
                if (existPost == null) throw new Exception("Post notfound");
                if (userId != existPost.AppUserId && !isAdmin) throw new Exception("You are not allowed to delete this post");
                _context.Likes.RemoveRange(existPost.Likes);
                var deletedMedia = new DeletedMedia
                {
                    MediaUrl = existPost.MediaUrl,
                };
                 await _context.DeletedMedias.AddAsync(deletedMedia);
                _context.Posts.Remove(existPost);
            if (isAdmin)
            {
                var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
                Log.Warning($"Post Deleted By Admin {userFullName}");
                ActionLog action = new()
                {
                    Action = "Deleted",
                    UserFullName = userFullName,
                    UserId = userId,
                    EntityName = existPost.Title.Substring(0,5)+"...",
                    EntityType = "Post",
                };
                await _context.AddAsync(action);
            }
            await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("PostDeleted", existPost.Id);
           
           
        }


        public async Task<PaginatedResult<PostDto>> GetAllPostByUserIdAsync(string id, int? categoryId = null, int? subCategoryId = null, bool? isVideo = null, int pageNumber=1,int pageCount=6)
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var query = _context.Posts
                .Include(p => p.AppUser)
                .Include(p => p.SubCategory)
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .Where(p => p.AppUserId == id)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (subCategoryId.HasValue)
                query = query.Where(p => p.SubCategoryId == subCategoryId.Value);

            if (isVideo.HasValue)
                query = query.Where(p => p.IsVideo == isVideo.Value);


            var totalCount=await query.CountAsync();

            var posts =await query.Skip((pageNumber - 1) * pageCount).Take(pageCount).Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Desc = p.Description,
                Category = p.Category.Name,
                SubCategory = p.SubCategory.Name,
                MediaUrl = p.MediaUrl,
                IsVideo = p.IsVideo,
                UserName = p.AppUser.FullName,
                AppUserId = p.AppUserId,
                UserImage = p.AppUser.ImageUrl,
                CommentCount = p.Comments.Count(),
                LikeCount = p.Likes.Count(),
                IsLiked = p.Likes.Any(l => l.AppUserId == userId)
            }).ToListAsync();


            return new PaginatedResult<PostDto>
            {
                posts = posts,
                TotalCount = totalCount,
            };
        }

        public async Task<IEnumerable<PostDto>> GetFollowingPosts(int page = 1, int limit = 6)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var followingIds = await _context.UserFollows
                                              .Where(u => u.FollowerId == userId && u.Followed.IsBanned!=true)
                                              .Select(u => u.FollowedId)
                                              .ToListAsync();

            var posts = await _context.Posts
                                       .Where(p => followingIds.Contains(p.AppUserId))
                                       .Include(p => p.AppUser)
                                       .Include(l => l.Likes)
                                       .Include(c => c.Comments)
                                       .ThenInclude(c => c.AppUser)
                                       .Include(c => c.Category)
                                       .Include(sc => sc.SubCategory)
                                       .OrderByDescending(p => p.CreatedDate)  
                                       .Skip((page - 1) * limit)  
                                       .Take(limit) 
                                       .ToListAsync();

            return posts.Select(x => new PostDto
            {
                Id = x.Id,
                Title = x.Title,
                Desc = x.Description,
                MediaUrl = x.MediaUrl,
                IsVideo = x.IsVideo,
                LikeCount = x.Likes.Count,
                IsLiked = x.Likes.Any(u => u.AppUserId == userId),
                CommentCount = x.Comments.Count,
                UserName = x.AppUser.FullName,
                UserImage = x.AppUser.ImageUrl,
                AppUserId = x.AppUser.Id,
                Category = x.Category.Name,
                SubCategory = x.SubCategory?.Name,
            }).ToList();
        }


        public async Task<PostDetailDto> GetPostFullData(int postId)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
               var existPost = await _context.Posts.Include(p => p.AppUser)
              .Include(l => l.Likes).Include(c => c.Comments).ThenInclude(c=>c.AppUser).Include(c=>c.Comments).ThenInclude(c=>c.Likes)
              .Include(c => c.Category).Include(sc => sc.SubCategory).OrderByDescending(c=>c.CreatedDate).Select(p=>new PostDetailDto
              {
                  Id = p.Id,
                  Title=p.Title,
                  Desc=p.Description,
                  CreatedDate=p.CreatedDate.ToString("g"),
                  Category=p.Category.Name,
                  SubCategory=p.SubCategory.Name,
                  MediaUrl=p.MediaUrl,
                  isVideo=p.IsVideo,
                  UserName=p.AppUser.FullName,
                  UserId=p.AppUserId,
                  UserImg=p.AppUser.ImageUrl,
                  LikeCount=p.Likes.Count(),
                  isLiked = p.Likes.Any(u=>u.AppUserId==userId),
                  IsMine=p.AppUserId==userId,
                  commenters=p.Comments.Select(c=>new CommentDto {Id=c.Id,PostId=c.PostId,IsHidden=c.IsHidden, IsPostOwner = p.AppUserId==userId,CommentText=c.Message,UserFullName=c.AppUser.FullName,UserImg=c.AppUser.ImageUrl,UserId=c.AppUserId,IsLiked=c.Likes.Any(l=>l.AppUserId==userId),IsMine=c.AppUserId==userId,LikeCount=c.Likes.Count(),CreatedDate=c.CreatedDate.ToString("g") }).ToList(),
              }).FirstOrDefaultAsync(p => p.Id == postId);
            if (existPost == null) throw new Exception("Post notfound");

            return existPost;
            
        }

        public async Task<PostDto> UpdateAsync(int id, PostUpdateDto data)
        {
            var currentUserId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var existPost = await _context.Posts
                .Include(p => p.AppUser)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existPost == null) throw new Exception("Post not found");
            if (existPost.AppUserId != currentUserId) throw new Exception("You are not allowed to update this post");

            bool isVideoUrl = existPost.IsVideo;
            string newMediaUrl = existPost.MediaUrl;
            if (data.CategoryId is not null && existPost.CategoryId != data.CategoryId && data.SubCategoryId is null)
            {
                existPost.SubCategoryId = null;
            }

            if (data.CategoryId is not null)
            {
                var existCategory = await _context.Categories.FindAsync(data.CategoryId);
                if (existCategory == null) throw new Exception("Category not found");
                existPost.CategoryId = (int)data.CategoryId;

            }

            if (data.SubCategoryId is not null)
            {
                var existSubCategory = await _context.SubCategories.FindAsync(data.SubCategoryId);
                if (existSubCategory == null) throw new Exception("SubCategory not found");
                existPost.SubCategoryId = data.SubCategoryId;
              
            }

            if (data.NewMediaUrl is not null)
            {
                var allowedImageTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
                var allowedVideoTypes = new[] { "video/mp4", "video/quicktime", "video/x-matroska" };

                var isImage = allowedImageTypes.Contains(data.NewMediaUrl.ContentType);
                var isVideo = allowedVideoTypes.Contains(data.NewMediaUrl.ContentType);
                if (!isImage && !isVideo)
                    throw new ArgumentException("You can only upload an image or video file.");
                if (isVideoUrl && !await data.NewMediaUrl.IsVideoDurationUnderAsync(60))
                {
                    throw new Exception("Video cannot be longer than 1 minute.");
                }
                var contentType = data.NewMediaUrl.ContentType.ToLower();
                isVideoUrl = contentType.StartsWith("video/");
                newMediaUrl = await _amazonS3.UploadFileAsync(data.NewMediaUrl);
            }

            if (!string.IsNullOrWhiteSpace(data.Title))
                existPost.Title = data.Title;

            if (!string.IsNullOrWhiteSpace(data.Description))
                existPost.Description = data.Description;
            var mediaUrl = new DeletedMedia
            {
                MediaUrl = existPost.MediaUrl,
            };
            await _context.DeletedMedias.AddAsync(mediaUrl);
            existPost.MediaUrl = newMediaUrl;
            existPost.IsVideo = isVideoUrl;

            await _context.SaveChangesAsync();

            return new PostDto
            {
                Id = existPost.Id,
                Title = existPost.Title,
                Desc = existPost.Description,
                MediaUrl = existPost.MediaUrl,
                IsVideo = existPost.IsVideo,
                Category = existPost.Category?.Name,
                SubCategory = existPost.SubCategory?.Name,
                AppUserId = existPost.AppUserId,
                UserName = existPost.AppUser?.UserName,
                UserImage = existPost.AppUser?.ImageUrl,
                LikeCount = existPost.Likes?.Count ?? 0,
                CommentCount = existPost.Comments?.Count ?? 0,
                IsLiked = existPost.Likes?.Any(l => l.AppUserId == currentUserId) ?? false
            };
        }




        public async Task<PaginatedResult<PostDto>> GetMyposts(int page = 1, int pageSize = 6)
        {
            var id = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var query = _context.Posts
                .Include(p => p.AppUser)
                .Include(p => p.SubCategory)
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .Include(p => p.Likes)
                .Where(p => p.AppUserId == id)
                .OrderByDescending(p => p.Id);

            var totalCount = await query.CountAsync();

            var posts = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Desc = p.Description,
                    Category = p.Category.Name,
                    SubCategory = p.SubCategory.Name,
                    MediaUrl = p.MediaUrl,
                    IsVideo = p.IsVideo,
                    UserName = p.AppUser.FullName,
                    AppUserId = p.AppUserId,
                    UserImage = p.AppUser.ImageUrl,
                    CommentCount = p.Comments.Count(),
                    LikeCount = p.Likes.Count(),
                    IsLiked = p.Likes.Any(l => l.AppUserId == id)
                })
                .ToListAsync();

            return new PaginatedResult<PostDto>
            {
                posts = posts,
                TotalCount = totalCount
            };
        }


        public async Task<IEnumerable<PostDto>> GetExplorePosts(int? category, int? subCategory, string? search, int page, int pageSize,string? mediaType)
        {
            var query = _context.Posts.Where(p=>p.AppUser.IsBanned!=true)
           .Include(p => p.AppUser)
           .Include(p => p.Likes)
           .Include(p => p.Comments)
           .AsQueryable();

            if (category is not null)
                query = query.Where(p => p.CategoryId == category);

            if (subCategory is not null)
                query = query.Where(p => p.SubCategoryId == subCategory);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.AppUser.FullName.ToLower().Contains(search.ToLower()));

            if (!string.IsNullOrEmpty(mediaType))
            {
                if (mediaType.ToLower() == "image")
                    query = query.Where(p => !p.IsVideo); 

                else if (mediaType.ToLower() == "video")
                    query = query.Where(p => p.IsVideo); 
            }

            int skip = (page - 1) * pageSize;

            var currentUserId = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var posts = await query
                .OrderByDescending(p => p.CreatedDate)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Desc = p.Description,
                    MediaUrl = p.MediaUrl,
                    IsVideo = p.IsVideo,
                    Category = p.Category.Name,
                    SubCategory = p.SubCategory.Name,
                    AppUserId = p.AppUserId,
                    UserName = p.AppUser.FullName,
                    UserImage = p.AppUser.ImageUrl,
                    LikeCount = p.Likes.Count,
                    CommentCount = p.Comments.Count,
                    IsLiked = currentUserId != null && p.Likes.Any(l => l.AppUserId == currentUserId)
                })
                .ToListAsync();

            return posts;
        }

            

     

        public async Task<GetPostForAdmin> GetPostForAdmin(int id)
        {
            var post = await _context.Posts.Include(p => p.Comments).Include(p => p.AppUser)
                .Select(p=>new GetPostForAdmin
                {
                    Id=p.Id,
                    Title=p.Title,
                    Desc = p.Description,
                    UserFullName = p.AppUser.FullName,
                    UserImage=p.AppUser.ImageUrl,
                    MediaUrl = p.MediaUrl,
                    IsVideo = p.IsVideo,
                    Comments = p.Comments.Select(c => new GetCommentForAdmin
                    {
                        Id = c.Id,
                        Content=c.Message,
                        UserFullName=c.AppUser.FullName,
                        UserId=c.AppUserId,
                        UserImage=c.AppUser.ImageUrl,
                        
                        
                    })
                }).FirstOrDefaultAsync(p => p.Id == id);
            return post;
        }

        public async Task<IEnumerable<PostDto>> GetLikedPostsAsync(int page, int pageSize)
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var likedPostIds = await _context.Likes
                .Where(l => l.AppUserId == userId)
                .Select(l => l.PostId)
                .ToListAsync();

            var posts = await _context.Posts
                .Where(p => likedPostIds.Contains(p.Id)) 
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Include(p => p.AppUser)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PostDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Desc = p.Description,
                    MediaUrl = p.MediaUrl,
                    IsVideo = p.IsVideo,
                    LikeCount = p.Likes.Count,
                    CommentCount = p.Comments.Count,
                    Category = p.Category.Name,
                    SubCategory = p.SubCategory != null ? p.SubCategory.Name : null,
                    AppUserId = p.AppUserId,
                    UserName = p.AppUser.UserName,
                    UserImage = p.AppUser.ImageUrl,
                    IsLiked = true
                })
                .ToListAsync();

            return posts;
        }


    }


}
