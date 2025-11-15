using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.SubCategory;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="Admin,SuperAdmin")]
    public class SubCategoryController : ControllerBase
    {
        private readonly ISubCategoryService _subCategoryService;
        public SubCategoryController(ISubCategoryService subCategoryService)
        {
            _subCategoryService = subCategoryService;
        }
        [HttpGet]
        public async Task<IActionResult> GetSubCategoryForAdmin([FromQuery] int pageNumber = 1,[FromQuery] int pageSize = 20,[FromQuery] string search = "")
        {
                  var subCategories = await _subCategoryService.GetSubCategoryForAdmin(pageNumber, pageSize, search);
                  return Ok(subCategories);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SubCategoryUpdateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var data = await _subCategoryService.UpdateAsync(id, request);
            return Ok(data);
        }

    }
}
