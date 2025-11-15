using Skill_Link__Final_Project_.DTOs.Post;
using Skill_Link__Final_Project_.Helper.Responses;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IPostService
    {
        Task CreateAsync(PostCreateDto data);
        Task<PostDto> UpdateAsync(int id, PostUpdateDto data);
        Task<PaginatedResult<PostDto>> GetAllPostByUserIdAsync(string id, int? categoryId = null, int? subCategoryId = null, bool? isVideo = null, int pageNumber = 1, int pageCount = 6);
        Task DeleteAsync(int id);
        Task<PostDetailDto> GetPostFullData(int postId);
        Task<IEnumerable<PostDto>> GetFollowingPosts(int page = 1, int limit = 6);
        Task<PaginatedResult<PostDto>>GetMyposts(int page=1,int pageSize=6);
        Task<IEnumerable<PostDto>> GetExplorePosts(int? category, int? subCategory, string? search, int page, int pageSize,string? mediaType);
        Task<GetPostForAdmin> GetPostForAdmin(int id);
        Task<IEnumerable<PostDto>> GetLikedPostsAsync(int page, int pageSize);
    }
}
