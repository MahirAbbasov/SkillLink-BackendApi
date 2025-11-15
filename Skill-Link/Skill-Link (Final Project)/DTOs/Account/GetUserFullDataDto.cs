using Service.DTOs.Comment;

namespace Service.DTOs.Account
{
    public class GetUserFullDataDto
    {
        public string FullName { get; set; }
        public string ImageUrl { get; set; }
        public List<CommentDto> Comments { get; set; }
    }
}
