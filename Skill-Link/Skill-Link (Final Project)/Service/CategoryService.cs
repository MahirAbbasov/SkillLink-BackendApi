using Microsoft.EntityFrameworkCore;
using Serilog;
using Skill_Link__Final_Project_.DTOs.Category;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Skill_Link__Final_Project_.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ILogger<CategoryService> _logger;
        public CategoryService(AppDbContext context,
                               IHttpContextAccessor contextAccessor,
                               ILogger<CategoryService> logger)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _logger = logger;
        }
        public async Task<CategoryAdminDto> CreateAsync(CategoryCreateDto data)
        {
            bool existData = await _context.Categories.AnyAsync(c => c.Name == data.Name);
            if (existData) throw new Exception("Exist Category Name");
            Category newCate = new Category();

            _logger.LogWarning("Creaeted Category {data.Name}",data.Name);
            newCate.Name = data.Name;
            await _context.Categories.AddAsync(newCate);
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            ActionLog action = new()
            {
                Action="Created",
                UserFullName=userFullName,
                UserId=userId,
                EntityName=data.Name,
                EntityType="Category",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();
            var newCategory = await _context.Categories.Include(c => c.Posts).Include(c => c.SubCategories).FirstOrDefaultAsync(c => c.Id == newCate.Id);
            return new CategoryAdminDto
            {
                Id = newCategory.Id,
                Name = newCategory.Name,
                SubCategoryCount = newCategory.SubCategories.Count(),
                PostCount = newCategory.Posts.Count(),
                CreatedDate = newCategory.CreatedDate.ToString("d")
            };
        }

        public async Task DeleteAsync(int id)
        {
            var existData=await _context.Categories.Include(c=>c.Posts).FirstOrDefaultAsync(c => c.Id == id);
            if (existData is null) throw new Exception("Category notfound");
            var hasPosts=existData.Posts.Any();
            if (hasPosts) throw new Exception("You cannot delete this category because there are posts here");
            _logger.LogWarning("Category Deleted  {existData.Name}",existData.Name);
            _context.Categories.Remove(existData);
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            ActionLog action = new()
            {
                Action = "Deleted",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = existData.Name,
                EntityType = "Category",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var data=await _context.Categories.Include(c=>c.SubCategories).Select(c=>new CategoryDto 
            { 
                Id = c.Id,
                Name = c.Name,

            }).ToListAsync();
            return data;
        }

        public async Task<IEnumerable<CategoryAdminDto>> GetAllCategoriesForAdmin(int pageNumber, int pageSize, string? search)
        {
            var query = _context.Categories
                .Include(c => c.Posts)
                .Include(c => c.SubCategories)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.ToLower().Contains(search.ToLower()));
            }

            var categories = await query
                .OrderBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CategoryAdminDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    SubCategoryCount = c.SubCategories.Count(),
                    PostCount = c.Posts.Count(),
                    CreatedDate = c.CreatedDate.ToString("d")
                })
                .ToListAsync();

            return categories;
        }


        public async Task UpdateAsync(int id,CategoryUpdateDto data)
        {
            if (id != data.Id) throw new Exception("Category notfound");
            var existCategory=await _context.Categories.FirstOrDefaultAsync(c=>c.Id == id);
            if (existCategory is null) throw new Exception("Category notfound");
            var existCategoryName=await _context.Categories.AnyAsync(c=>c.Name == data.Name && c.Id!=data.Id);
            if (existCategoryName) throw new Exception("Exist category name");
            _logger.LogWarning($"Category Updated from {existCategory.Name} to {data.Name}");
            existCategory.Name = data.Name;
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            ActionLog action = new()
            {
                Action = "Updated",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = data.Name,
                EntityType = "Category",
            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();

        }
    }
}
