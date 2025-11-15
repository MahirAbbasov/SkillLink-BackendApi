using Microsoft.EntityFrameworkCore;
using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.DTOs.Specialization;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using System.Security.Claims;

namespace Skill_Link__Final_Project_.Service
{
    public class SpecializationService : ISpecializationService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ILogger<SpecializationService> _logger;
        public SpecializationService(AppDbContext context,
                                     IHttpContextAccessor contextAccessor,
                                     ILogger<SpecializationService> logger)
        {
            _context = context;
            _contextAccessor = contextAccessor;
            _logger = logger;
        }
        public async Task<SpecializationAdminDto> CreateAsync(SpecializationCreateDto dto)
        {
            var existName = await _context.Specializations.FirstOrDefaultAsync(s=>s.Name==dto.Name);
            if (existName is not null) throw new Exception("Exist Specialization Name");
            Specialization newData = new Specialization()
            {
                Name = dto.Name,
            };
            await _context.Specializations.AddAsync(newData);
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            _logger.LogWarning("Specialization Created  {dto.Name}", dto.Name);

            ActionLog action = new()
            {
                Action = "Created",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = dto.Name,
                EntityType = "Specialization",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();

            return new SpecializationAdminDto
            {
                Name = newData.Name,
                Id = newData.Id,
                Users=0
            };
        }

        public async Task DeleteAsync(int id)
        {
            var existData=await _context.Specializations.FindAsync(id);
            if (existData is null) throw new Exception("Specialization notfound");
            _context.Specializations.Remove(existData);
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            _logger.LogWarning("Specialization Deleted  {existData.Name}", existData.Name);

            ActionLog action = new()
            {
                Action = "Deleted",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = existData.Name,
                EntityType = "Specialization",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<SpecializationDto>> GetAll()
        {
           var allData= await _context.Specializations.Select(s=>new SpecializationDto
            {
                Id = s.Id,
                Name = s.Name,
            }).ToListAsync();
            return allData;
        }

        public async Task<IEnumerable<SpecializationAdminDto>> GetAllSpecializationForAdmin(int pageNumber, int pageSize, string search = "")
        {
            var query = _context.Specializations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(sp => sp.Name.ToLower().Contains(search));
            }

            var specializations = await query
                .OrderByDescending(sp => sp.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(sp => new SpecializationAdminDto
                {
                    Id = sp.Id,
                    Name = sp.Name,
                    Users = sp.AppUsers.Count() 
                })
                .ToListAsync();

            return specializations;
        }


        public async Task<SpecializationDto> GetById(int id)
        {
            var data = await _context.Specializations.FindAsync(id);
            if (data is null) throw new Exception("Specialization notfound");
            return new SpecializationDto { Id=data.Id, Name=data.Name };
        }

        public async Task UpdateAsync(int id, SpecializationUpdateDto dto)
        {
            var existData = await _context.Specializations.FindAsync(id);
            if (existData is null) throw new Exception("Specialization notfound");
            existData.Name=dto.NewName;
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
            _logger.LogWarning("Specialization Updated  {dto.NewName}", dto.NewName);

            ActionLog action = new()
            {
                Action = "Updated",
                UserFullName = userFullName,
                UserId = userId,
                EntityName = existData.Name,
                EntityType = "Specialization",

            };
            await _context.ActionLogs.AddAsync(action);
            await _context.SaveChangesAsync();


        }
    }
}
