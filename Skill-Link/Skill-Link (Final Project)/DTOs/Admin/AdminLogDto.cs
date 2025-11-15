namespace Skill_Link__Final_Project_.DTOs.Admin
{
    public class AdminLogDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? UserFullName { get; set; }
        public string? Action { get; set; }
        public string? EntityType { get; set; }
        public string? EntityName { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
