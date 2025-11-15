namespace Skill_Link__Final_Project_.DTOs.UserReport
{
    public class UserReportDto
    {
        public int Id { get; set; }
        public string TargetType { get; set; }
        public string Reason { get; set; }
        public string? Note { get; set; }

        public string ReporterId { get; set; }
        public string ReporterFullName { get; set; }

        public string ReportedUserId { get; set; }
        public string ReportedUserFullName { get; set; }

        public string? RelatedPostId { get; set; }
        public string? RelatedCommentId { get; set; }
    }
}
