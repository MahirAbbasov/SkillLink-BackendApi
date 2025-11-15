using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryAdminDto> CreateAsync(CategoryCreateDto data);
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task DeleteAsync(int id);
        Task UpdateAsync(int id,CategoryUpdateDto data);
        Task<IEnumerable<CategoryAdminDto>> GetAllCategoriesForAdmin(int pageNumber, int pageSize, string? search);
    }
}
