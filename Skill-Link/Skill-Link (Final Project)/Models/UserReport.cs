namespace Skill_Link__Final_Project_.Models
{
    public class UserReport : BaseEntity
    {
        public string ReporterId { get; set; }
        public AppUser Reporter { get; set; }
        public string ReportedUserId { get; set; }
        public AppUser ReportedUser { get; set; }
        public string Reason { get; set; }
        public string? Note { get; set; }
        public string? RelatedCommentId { get; set; }
        public string? RelatedPostId { get; set; }
        public string TargetType { get; set; }
    }
}
