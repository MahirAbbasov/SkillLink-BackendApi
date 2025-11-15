namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class GetPostForUpdateDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string MediaUrl { get; set; }
    }
}
