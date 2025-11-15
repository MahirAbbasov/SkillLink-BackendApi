using Microsoft.EntityFrameworkCore;
using Skill_Link__Final_Project_.DTOs.SubCategory;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Skill_Link__Final_Project_.Service
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ILogger<SubCategoryService> _logger;
        public SubCategoryService(AppDbContext context,
                                  IHttpContextAccessor httpContextAccessor,
                                  ILogger<SubCategoryService> logger)
        {
            _context = context;
            _contextAccessor = httpContextAccessor;
            _logger = logger;
        }
        public async Task<SubCategoryAdminDto> CreateAsync(SubCategoryCreateDto data)
        {
            SubCategory subCategory = new SubCategory();
            var existSubCategoryName = await _context.SubCategories.AnyAsync(c => c.Name == data.Name);
            var existCategory = await _context.Categories.FindAsync(data.CategoryId);
            if (existCategory == null) throw new Exception("Category notfound");
            if (existSubCategoryName)  throw new Exception("Exist SubCategory Name");
            subCategory.CategoryId=data.CategoryId;
            subCategory.Name=data.Name;
            await _context.SubCategories.AddAsync(subCategory);
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            _logger.LogWarning("Created SubCategory {data.Name}", data.Name);
            ActionLog action = new()
            {
                Action = "Created",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = data.Name,
                EntityType = "SubCategory",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();
           
           
            return new SubCategoryAdminDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                CategoryName=existCategory.Name,
                CategoryId=existCategory.Id
                
            };
        }

        public async Task DeleteAsync(int id)
        {
            var userId=_contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            var existSubCategory=await _context.SubCategories.FindAsync(id);
            if (existSubCategory == null) throw new Exception("SubCategory notfound");
            _context.SubCategories.Remove(existSubCategory);
            _logger.LogWarning("Deleted SubCategory {existSubCategory.Name}", existSubCategory.Name);

            ActionLog action = new()
            {
                Action = "Deleted",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = existSubCategory.Name,
                EntityType = "SubCategory",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<SubCategoryDto>> GetAllAsync()
        {
            var datas=await _context.SubCategories.Select(sc=>new SubCategoryDto
            {
                Id=sc.Id,
                Name=sc.Name,
            }).ToListAsync();
            return datas;
        }

        public async Task<IEnumerable<SubCategoryDto>> GetSubCategoryByCategoryId(int categoryid)
        {
            var existCategory=await _context.Categories.FindAsync(categoryid);
            if (existCategory == null) throw new Exception("Category notfound");
            var subCategories=await _context.SubCategories.Where(sc=>sc.CategoryId==categoryid).Select(sc=>new SubCategoryDto
            {
                Id = sc.Id,
                Name=sc.Name

            }).ToListAsync();
            return subCategories;
        }

        public async Task<IEnumerable<SubCategoryAdminDto>> GetSubCategoryForAdmin(int pageNumber, int pageSize, string search = "")
        {
            var query = _context.SubCategories
                .Include(sc => sc.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(sc =>
                    sc.Name.ToLower().Contains(search) ||
                    sc.Category.Name.ToLower().Contains(search));
            }

            var subCategories = await query
                .OrderBy(sc => sc.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new SubCategoryAdminDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category.Name

                })
                .ToListAsync();

            return subCategories;
        }


        public async Task<SubCategoryAdminDto> UpdateAsync(int id,SubCategoryUpdateDto data)
        {
            var existSubCategory = await _context.SubCategories.FindAsync(id);
            if (existSubCategory == null) throw new Exception("SubCategory notfound");
            var existName =await _context.SubCategories.AnyAsync(sc=>sc.Name == data.Name && sc.Id !=data.Id);
            if (existName) throw new Exception("Exist SubCategory Name");
            var existCategory = await _context.Categories.FindAsync(data.CategoryId);
            if (existCategory == null) throw new Exception("Category notfound");
            _logger.LogWarning($"Updated SubCategory from {existSubCategory.Name} to {data.Name}");

            existSubCategory.Name=data.Name;
            existSubCategory.CategoryId = data.CategoryId;
            _context.SubCategories.Update(existSubCategory);
            
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;

            ActionLog action = new()
            {
                Action = "Updated",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = data.Name,
                EntityType = "SubCategory",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();

            return new SubCategoryAdminDto
            {
                Id = id,
                CategoryName = existSubCategory.Category.Name,
                Name= existSubCategory.Name
            };
        }
    }
}
