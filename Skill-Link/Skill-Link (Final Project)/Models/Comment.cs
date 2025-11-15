namespace Skill_Link__Final_Project_.Models
{
    public class Comment : BaseEntity
    {
        public string Message { get; set; }
        public int PostId { get; set; }
        public Post Post { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public bool IsHidden { get; set; }=false;
        public ICollection<Like> Likes { get; set; }
    }
}
