using Microsoft.AspNetCore.Identity;

namespace Skill_Link__Final_Project_.Models
{
    public class AppUser : IdentityUser
    {
        public string? ImageUrl { get; set; }
        public string FullName { get; set; }
        public bool IsBanned { get; set; } = false;
        public DateTime? EndBanTime { get; set; }
        public DateTime RegisterDate { get; set; }= DateTime.Now;
        public int? SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
        public ICollection<Post> Posts { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<Like> Likes { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<UserFollow> Following { get; set; }
        public ICollection<UserFollow> Followers { get; set; }
        public ICollection<PrivateChat> SentMessages { get; set; }
        public ICollection<PrivateChat> ReceivedMessages { get; set; }
    }
}
