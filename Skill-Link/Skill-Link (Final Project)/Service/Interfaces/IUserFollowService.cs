using Skill_Link__Final_Project_.DTOs.UserFollow;
using Skill_Link__Final_Project_.Models;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IUserFollowService
    {
        Task CreateAsync(string id);
        Task DeleteAsync(string id);
        Task<IEnumerable<UserFollowDto>> GetAllByUserIdFollowers(string id);
        Task<IEnumerable<UserFollowDto>> GetAllByUserIdFollowings(string id);
        Task<IEnumerable<UserFollowDto>> GetAllMyFollowers();
        Task<IEnumerable<UserFollowDto>> GetAllMyFollowing();

    }
}
