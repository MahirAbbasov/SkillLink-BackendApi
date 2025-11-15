namespace Skill_Link__Final_Project_.Models
{
    public class PrivateChat : BaseEntity
    {
        public string SenderId { get; set; }
        public AppUser Sender { get; set; }
        public string ReceiverId { get; set; }
        public AppUser Receiver { get; set; }
        public string Message { get; set; }
    }
}
