using Microsoft.Extensions.Hosting;

namespace Skill_Link__Final_Project_.Models
{
    public class SubCategory :BaseEntity
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<Post> Posts { get; set; }
    }
}
