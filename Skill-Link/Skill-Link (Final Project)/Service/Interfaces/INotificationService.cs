using Skill_Link__Final_Project_.DTOs.Notification;
using Skill_Link__Final_Project_.Models;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface INotificationService
    {
        Task Create(NotificationCreateDto dto);
        Task Delete(Notification data);
        Task<IEnumerable<NotificationDto>> GetAll();
    }
}
