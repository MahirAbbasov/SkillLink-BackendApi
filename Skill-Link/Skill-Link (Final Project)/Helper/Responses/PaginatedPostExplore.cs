using Skill_Link__Final_Project_.DTOs.Post;

namespace Skill_Link__Final_Project_.Helper.Responses
{
    public class PaginatedPostExplore
    {
        public IEnumerable<PostDto> Posts { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public bool HasMore { get; set; }
    }
}
