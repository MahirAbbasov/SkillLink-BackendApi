using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="SuperAdmin")]
    public class LogController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public LogController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllLogs([FromQuery] AdminLogFilterDto filter)
        {
            var logs = await _accountService.GetAllLogs(filter);
            return Ok(logs);          
        }
    }
}
