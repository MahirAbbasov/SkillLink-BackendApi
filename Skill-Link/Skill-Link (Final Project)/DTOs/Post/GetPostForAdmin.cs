using Skill_Link__Final_Project_.DTOs.Comment;

namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class GetPostForAdmin
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string UserImage { get; set; }
        public string MediaUrl { get; set; }
        public string Desc { get; set; }
        public string UserFullName { get; set; }
        public bool IsVideo { get; set; }
        public IEnumerable<GetCommentForAdmin> Comments { get; set; }

    }
}
