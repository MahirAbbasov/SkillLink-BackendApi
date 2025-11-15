namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string MediaUrl { get; set; }
        public bool IsVideo { get; set; }
        public string Category { get; set; }
        public string? SubCategory { get; set; }
        public string AppUserId { get; set; }
        public string UserName { get; set; }
        public string UserImage { get; set; }
        public int  LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsLiked { get; set; }
    }
}
