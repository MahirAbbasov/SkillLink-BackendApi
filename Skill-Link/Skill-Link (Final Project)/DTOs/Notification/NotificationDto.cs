namespace Skill_Link__Final_Project_.DTOs.Notification
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public string UserImg { get; set; }
        public string UserFullName { get; set; }
        public string Type { get; set; }
        public string ActionDate { get; set; }
        public int? PostId { get; set; }
        public int? CommentId { get; set; }
    }
}
