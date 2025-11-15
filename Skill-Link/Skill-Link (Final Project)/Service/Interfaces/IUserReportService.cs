using Skill_Link__Final_Project_.DTOs.UserReport;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IUserReportService
    {
        Task<bool> CreateReportAsync(UserReportCreateDto dto);
        Task DeleteReportAsync(string id);
        Task<IEnumerable<UserReportDto>> GetAllAsync(string filter);
    }
}
