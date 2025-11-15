using Skill_Link__Final_Project_.DTOs.Like;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface ILikeService
    {
        Task CreatePostLikeAsync(int postId);
        Task DeletePostLikeAsync(int postId);
        Task CreateCommentLikeAsync(int commentId);
        Task DeleteCommentLikeAsync(int commentId);
        Task<IEnumerable<LikeDto>> GetAllLiker(int postId);
        Task<IEnumerable<LikeDto>> GetAllLikersByPostId(int postId);
        Task<IEnumerable<CommentLikersDto>> GetAllLikerByCommentId(int commentId);
    }
}
