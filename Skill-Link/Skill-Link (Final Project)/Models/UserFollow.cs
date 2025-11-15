namespace Skill_Link__Final_Project_.Models
{
    public class UserFollow 
    {
        public string FollowerId { get; set; }
        public AppUser Follower { get; set; }
        public string FollowedId { get; set; }
        public AppUser Followed { get; set; }
    }
}
