using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service.DTOs.Account;
using Skill_Link__Final_Project_.DTOs.Account;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<AppUser> _userManager;
        public AccountController(IAccountService accountService,
                                 UserManager<AppUser> userManager)
        {
            _accountService = accountService;
        }
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var result = await _accountService.RegisterAsync(request);
            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Success);
        }
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var result = await _accountService.ConfirmEmailAsync(userId, token);
            if (result)
            {
                return Ok("Success");
            }
            return BadRequest("Email not confirm");
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var response = await _accountService.LoginAsync(request);
            if (!response.Success) return BadRequest(response.ErrorMessage);
           
            return Ok(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserInfo()
        {
            var user = await _accountService.GetUserLoginInfo();
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUserSpecialization([FromRoute] int id)
        {
            await _accountService.UpdateUserSpecialization(id);
            return Ok();
        }


        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserProfile([FromRoute] string id)
        {
            var data = await _accountService.GetUserProfil(id);
            return Ok(data);
        }
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserDto dto)
        {
            await _accountService.UserUpdate(dto);
            return Ok();
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetMyInfo()
        {
            var data=await _accountService.GetMyProfile();
            return Ok(data);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllSuggestUser(int page = 1, int limit = 10)
        {
            var users=await _accountService.GetAllSuggestUser(page,limit);
            return Ok(users);
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request)
        {
            await _accountService.ForgotPassword(request);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var result = await _accountService.ResetPassword(model);
            if (!result) return BadRequest("Could not reset password.");

            return Ok("Password reset successfully.");
        }


        [HttpPost]
       public async Task<IActionResult> ContactMail([FromBody] ContactMail model)
       {
           if (!ModelState.IsValid)
               return BadRequest(ModelState);
       
           await _accountService.ContactMail(model.FullName, model.Email, model.Message);
           return Ok(new { message = "Message sent successfully." });
       }









        //[HttpPost]
        //public async Task<IActionResult> CreateRoles()
        //{
        //    await _accountService.CreateRoleAsync();
        //    return Ok();
        //}
    }
}
