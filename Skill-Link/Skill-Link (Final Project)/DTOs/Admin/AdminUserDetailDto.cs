namespace Skill_Link__Final_Project_.DTOs.Admin
{
    public class AdminUserDetailDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public string ImageUrl { get; set; }
        public IEnumerable<string> Roles { get; set; }
        public bool IsConfirmed { get; set; }
        public int PostCount { get; set; }
        public int LikeCount { get; set; }
        public int FollowerCount { get; set; }
        public int FollowingCount { get; set; }
        public int SentMessagesCount { get; set; }
        public int ReceivedMessagesCount { get; set; }
        public int CommentsCount { get; set; }
        public int NotificationCount { get; set; }
        public bool IsBanned { get; set; }
        public bool IsMine { get; set; }
    }
}
