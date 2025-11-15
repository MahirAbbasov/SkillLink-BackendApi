using Skill_Link__Final_Project_.DTOs.PrivateChat;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface IPrivateChatService
    {
        Task<int> Create(PrivateChatCreateDto dto);
        Task Delete(int id);
        Task Update(int id, PrivateChatUpdateDto dto);
        Task<IEnumerable<PrivateChatDto>> GetAllMessageWithUser(string id);
        Task<IEnumerable<ExistUserDto>> GetExistUsers();
    }
}
