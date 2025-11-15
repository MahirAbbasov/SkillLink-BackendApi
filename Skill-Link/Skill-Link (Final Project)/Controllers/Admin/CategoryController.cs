using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.Category;
using Skill_Link__Final_Project_.Service;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("Admin/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _category;
        public CategoryController(ICategoryService category)
        {
            _category = category;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategoryForAdmin([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var categories = await _category.GetAllCategoriesForAdmin(pageNumber, pageSize, search);
            return Ok(categories);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var newData= await _category.CreateAsync(request);
            return Ok(newData);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (id <= 0) return BadRequest("Category not exist");
            await _category.DeleteAsync(id);
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CategoryUpdateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _category.UpdateAsync(id,request);
            return Ok();
        }
    }
}
