using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.Specialization;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="Admin,SuperAdmin")]
    public class SpecializationController : ControllerBase
    {
        private readonly ISpecializationService _specializationService;
        public SpecializationController(ISpecializationService specializationService)
        {
            _specializationService = specializationService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSpecializationForAdmin([FromQuery] int pageNumber, [FromQuery] int pageSize, [FromQuery] string search)
        {
            var datas=await _specializationService.GetAllSpecializationForAdmin(pageNumber, pageSize, search);
            return Ok(datas);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SpecializationCreateDto request)
        {
            var newData=await _specializationService.CreateAsync(request);
            return Ok(newData);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SpecializationUpdateDto request)
        {
            if (id <= 0) return BadRequest();
            await _specializationService.UpdateAsync(id, request);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int? id)
        {
            if (id == null) return BadRequest();
            await _specializationService.DeleteAsync((int)id);
            return NoContent();
        }
    }
}
