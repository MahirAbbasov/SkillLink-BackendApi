using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.DTOs.Account;
using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin[controller]/[action]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetTopFiveUsersByFollower()
        {
            var datas = await _accountService.GetTopFiveUsersByFollower();
            return Ok(datas);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetUserForAdmin([FromRoute] string id)
        {
            var datas=await _accountService.GetUserForAdmin(id);
            return Ok(datas);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetDashboardTotalCount()
        {
            var data=await _accountService.GetDashboardTotalCount();
            return Ok(data);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetPostCountByCategory()
        {
            var datas=await _accountService.GetPostCountByCategory();
            return Ok(datas);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetRecentUsers()
        {
            var datas=await _accountService.GetRecentUsers();
            return Ok(datas);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> GetRecentPosts()
        {
            var datas = await _accountService.GetRecentPosts();
            return Ok(datas);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> UpdateUserBanned([FromRoute] string id, [FromBody] BanUserDto request)
        {
            await _accountService.UpdateUserBanned(id,request.banDuration);
            return Ok();
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]

        public async Task<IActionResult> ManagementUserInfo()
        {
            var data=await _accountService.ManagementUserInfo();
            return Ok(data);
        }
        [HttpDelete]
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> DeleteRole([FromBody] AddOrDeleteRoleDto request)
        {
            var response=await _accountService.DeleteRoleFromUserAsync(request);
            if (response.IsSuccess == false) return BadRequest(response.Message);
            return Ok(response);
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> AddRoleToUser([FromBody] AddOrDeleteRoleDto request)
        {
            var response = await _accountService.AddRoleToUserAsync(request);
            if (response.IsSuccess == false) return BadRequest(response.Message);
            return Ok(response);    
        }
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> GetRolesForAdd()
        {
            var roles=await _accountService.GetRolesForAdd();
            return Ok(roles);
        }
    }
}
