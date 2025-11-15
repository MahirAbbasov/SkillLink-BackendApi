using Skill_Link__Final_Project_.DTOs.Post;

namespace Skill_Link__Final_Project_.DTOs.Account
{
    public class UserDetailDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string ImageUrl { get; set; }
        public string Specialization { get; set; }
        public int? FollowerCount { get; set; }
        public int? FollwingCount { get; set; }
        public int? PostCount { get; set; }
        public bool Follow { get; set; }
    }
}
