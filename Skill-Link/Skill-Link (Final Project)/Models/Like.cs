namespace Skill_Link__Final_Project_.Models
{
    public class Like : BaseEntity
    {
        public int? PostId { get; set; }
        public Post Post { get; set; }
        public int? CommentId { get; set; }
        public Comment Comment { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
