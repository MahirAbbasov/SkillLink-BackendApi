using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Skill_Link__Final_Project_.DTOs.UserReport;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Skill_Link__Final_Project_.Service
{
    public class UserReportService : IUserReportService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _contextAccessor;

        public UserReportService(AppDbContext context,
                                UserManager<AppUser> userManager,
                                IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _contextAccessor = httpContextAccessor;
        }

        public async Task<bool> CreateReportAsync(UserReportCreateDto dto)
        {
            string reporterId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
            bool existReport=await _context.UserReports.AnyAsync(ur=>
            ur.ReporterId== reporterId &&
            ur.ReportedUserId==dto.ReportedUserId && 
            ur.TargetType==dto.TargetType && 
            ur.RelatedPostId == dto.RelatedPostId &&
            ur.RelatedCommentId==dto.RelatedCommentId);

            if (existReport) throw new Exception("You have already complained");
            var reporter = await _userManager.FindByIdAsync(reporterId);
            if (reporter == null)
                throw new Exception("Reporter not found");

            var reportedUser = await _userManager.FindByIdAsync(dto.ReportedUserId);
            if (reportedUser == null)
                throw new Exception("Reported user not found");
            var report = new UserReport
            {
                ReporterId = reporterId,
                ReportedUserId = dto.ReportedUserId,
                Reason = dto.Reason,
                Note = dto.Note,
                RelatedCommentId = dto.RelatedCommentId,
                RelatedPostId = dto.RelatedPostId,
                TargetType = dto.TargetType, 
                CreatedDate = DateTime.UtcNow
            };
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userFullName = _contextAccessor.HttpContext?.User?.Identity?.Name;
           

            await _context.UserReports.AddAsync(report);
            var result=await _context.SaveChangesAsync();
            return result>0;
        }

        public async Task DeleteReportAsync(string id)
        {
            var existReport = await _context.UserReports.FirstOrDefaultAsync(m=>m.ReportedUserId==id);
            if (existReport is null) throw new Exception("User Not Found");
            _context.UserReports.Remove(existReport);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<UserReportDto>> GetAllAsync(string filter)
        {
            var query = _context.UserReports
             .Include(r => r.Reporter)
             .Include(r => r.ReportedUser)
             .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter) && filter != "All")
            {
                query = query.Where(r => r.TargetType == filter);
            }

            return await query
                .Select(r => new UserReportDto
                {
                    Id = r.Id,
                    TargetType = r.TargetType,
                    Reason = r.Reason,
                    Note = r.Note,
                    ReporterId = r.ReporterId,
                    ReporterFullName = r.Reporter.FullName,
                    ReportedUserId = r.ReportedUserId,
                    ReportedUserFullName = r.ReportedUser.FullName,
                    RelatedPostId = r.RelatedPostId,
                    RelatedCommentId = r.RelatedCommentId
                })
                .ToListAsync();
        }
    }
}
