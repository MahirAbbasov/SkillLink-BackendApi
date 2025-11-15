using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.DTOs.Specialization;
using Skill_Link__Final_Project_.Models;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface ISpecializationService
    {
        Task<SpecializationAdminDto> CreateAsync(SpecializationCreateDto dto);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id,SpecializationUpdateDto dto);
        Task<IEnumerable<SpecializationDto>> GetAll();
        Task<SpecializationDto> GetById(int id);
        Task<IEnumerable<SpecializationAdminDto>> GetAllSpecializationForAdmin(int pageNumber, int pageSize, string? search="");
    }
}
