namespace Skill_Link__Final_Project_.DTOs.PrivateChat
{
    public class PrivateChatDto
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public bool FromMe { get; set; }
        public string CreatedDate { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
    }
}
