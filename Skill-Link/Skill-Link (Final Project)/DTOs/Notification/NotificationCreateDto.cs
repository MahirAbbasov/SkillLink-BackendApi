namespace Skill_Link__Final_Project_.DTOs.Notification
{
    public class NotificationCreateDto
    {
        public string ReceiverId { get; set; }
        public string SenderId { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public int? PostId { get; set; }
        public int? CommentId { get; set; }
    }
}
