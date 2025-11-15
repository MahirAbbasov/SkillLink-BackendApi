namespace Skill_Link__Final_Project_.DTOs.Admin
{
    public class AdminLogFilterDto
    {
        public string? EntityType { get; set; }
        public string? Action { get; set; }
        public string? UserFullName { get; set; }
        public TimeSpan? AfterTime { get; set; }
        public string? SelectedDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 15;
    }
}
