using Skill_Link__Final_Project_.DTOs.Account;

namespace Skill_Link__Final_Project_.Helper.Responses
{
    public class SuggestUserPaginate
    {
        public IEnumerable<SuggestUserDto>  Users { get; set; }
        public int TotalCount { get; set; }
    }
}
