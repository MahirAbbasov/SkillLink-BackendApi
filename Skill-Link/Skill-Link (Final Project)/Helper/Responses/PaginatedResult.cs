namespace Skill_Link__Final_Project_.Helper.Responses
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> posts { get; set; }
        public int TotalCount { get; set; }
    }
}
