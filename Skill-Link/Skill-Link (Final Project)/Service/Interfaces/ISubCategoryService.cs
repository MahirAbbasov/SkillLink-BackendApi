using Skill_Link__Final_Project_.DTOs.SubCategory;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface ISubCategoryService
    {
        Task<SubCategoryAdminDto> CreateAsync(SubCategoryCreateDto data);
        Task<IEnumerable<SubCategoryDto>> GetAllAsync();
        Task<SubCategoryAdminDto> UpdateAsync(int id,SubCategoryUpdateDto data);
        Task DeleteAsync(int id);
        Task<IEnumerable<SubCategoryDto>> GetSubCategoryByCategoryId(int categoryid);
        Task<IEnumerable<SubCategoryAdminDto>> GetSubCategoryForAdmin(int pageNumber, int pageSize, string search = "");

    }
}
