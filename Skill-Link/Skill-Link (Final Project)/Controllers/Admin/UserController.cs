using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="Admin,SuperAdmin")]
    public class UserController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public UserController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUserForAdmin([FromQuery] int pageNumber, [FromQuery] int pageSize, [FromQuery] string? search,[FromQuery]string sortOrder, [FromQuery] string status)
        {
            var datas=await _accountService.GetAllUserForAdmin(pageNumber, pageSize, search,sortOrder,status);
            return Ok(datas);
        }
    }
}
