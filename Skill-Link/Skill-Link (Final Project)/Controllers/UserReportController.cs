using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.UserReport;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    //[Authorize]
    public class UserReportController : ControllerBase
    {
        private readonly IUserReportService _userReportService;

        public UserReportController(IUserReportService userReportService)
        {
            _userReportService = userReportService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserReportCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool result=await _userReportService.CreateReportAsync(dto);
            if (!result)
            {
                return StatusCode(500, "Failed to Create Report");

            }
            return Ok("Report submitted successfully.");
            
        }
        [HttpGet]
        public async Task<IActionResult> GetAllReports([FromQuery] string filter = "All")
        {
            var reports = await _userReportService.GetAllAsync(filter);
            return Ok(reports);
        }
        [HttpPut("id")]
        public async Task<IActionResult> DeleteReportAsync(string id)
        {
            if (id == null) return BadRequest("User not Found");
            await _userReportService.DeleteReportAsync(id);
            return NoContent();
        }
    }
}
