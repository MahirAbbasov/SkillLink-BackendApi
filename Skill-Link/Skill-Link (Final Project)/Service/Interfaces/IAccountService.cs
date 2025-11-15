using Service.DTOs.Account;
using Skill_Link__Final_Project_.DTOs.Account;
using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.Helper.Responses;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IAccountService
    {
        Task<RegisterResponse> RegisterAsync(RegisterDto model);
        Task<LoginResponse> LoginAsync(LoginDto model);
        Task CreateRoleAsync();
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<ResponseInfo> AddRoleToUserAsync(AddOrDeleteRoleDto data);
        Task<ResponseInfo> DeleteRoleFromUserAsync(AddOrDeleteRoleDto data);
        Task<bool> ConfirmEmailAsync(string userId, string token);
        Task<AppUserDto> GetUserLoginInfo();
        Task UpdateUserSpecialization(int specializationId);
        Task<UserDetailDto> GetUserProfil(string id);
        Task UserUpdate(UpdateUserDto dto);
        Task<MyProfileinfoDto> GetMyProfile();
        Task<SuggestUserPaginate> GetAllSuggestUser(int page = 1, int limit = 10);
        Task ForgotPassword(ForgotPasswordDto model);
        Task<bool> ResetPassword(ResetPasswordDto dto);
        Task<IEnumerable<TopUsersDto>> GetTopFiveUsersByFollower();
        Task<AdminUserDetailDto> GetUserForAdmin(string id);
        Task<DashboardTotalCountDto> GetDashboardTotalCount();
        Task<IEnumerable<PostCountCategorydto>> GetPostCountByCategory();
        Task<IEnumerable<RecentUserDto>> GetRecentUsers();
        Task<IEnumerable<RecentPostDto>> GetRecentPosts();
        Task UpdateUserBanned(string targetUserId,int banDuration);
        Task<ManagementUserDto> ManagementUserInfo();
        Task<IEnumerable<UserPageDto>> GetAllUserForAdmin(int pageNumber, int pageSize, string? search, string sortOrder = "desc", string status = "all");
        Task<IEnumerable<AdminLogDto>> GetAllLogs(AdminLogFilterDto filter);
        Task ContactMail(string name, string email, string message);
        Task<IEnumerable<GetRolesForAdd>> GetRolesForAdd();
       
    }
}
