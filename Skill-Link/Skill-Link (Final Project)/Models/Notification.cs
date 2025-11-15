namespace Skill_Link__Final_Project_.Models
{
    public class Notification : BaseEntity
    {
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public string  SenderId { get; set; }
        public int? PostId { get; set; }
        public int? CommentId { get; set; }
        public AppUser Sender { get; set; }
    }
}
