namespace Skill_Link__Final_Project_.DTOs.Admin
{
    public class ManagementUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ImageUrl { get; set; }
        public IEnumerable<string> Roles { get; set; }
    }
}
