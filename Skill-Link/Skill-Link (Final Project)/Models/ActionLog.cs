namespace Skill_Link__Final_Project_.Models
{
    public class ActionLog :BaseEntity
    {
        public string? UserId { get; set; }
        public string? UserFullName { get; set; }
        public string? Action { get; set; }
        public string? EntityType { get; set; }
        public string? EntityName { get; set; }
    }
}
