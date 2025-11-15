using Microsoft.Extensions.Hosting;

namespace Skill_Link__Final_Project_.Models
{
    public class Category :BaseEntity
    {
        public string Name { get; set; }
        public ICollection<SubCategory> SubCategories { get; set; }
        public ICollection<Post> Posts { get; set; }
    }
}
