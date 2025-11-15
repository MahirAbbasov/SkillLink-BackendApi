using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var datas = await _notificationService.GetAll();
            return Ok(datas);
        }
    }
}
