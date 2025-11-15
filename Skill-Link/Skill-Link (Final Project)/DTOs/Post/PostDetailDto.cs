using Service.DTOs.Comment;
using Skill_Link__Final_Project_.DTOs.Like;

namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class PostDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string MediaUrl { get; set; }
        public bool isVideo { get; set; }
        public string CreatedDate { get; set; }
        public string UserImg { get; set; }
        public string UserName { get; set; }
        public string UserId { get; set; }
        public string Spec { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int LikeCount { get; set; }
        public bool isLiked { get; set; }
        public bool IsMine { get; set; }
        public IEnumerable<CommentDto> commenters { get; set; }
    }
}
