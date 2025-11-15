namespace Skill_Link__Final_Project_.Models
{
    public class Specialization : BaseEntity
    {
        public string  Name { get; set; }
        public ICollection<AppUser> AppUsers { get; set; }
    }
}
