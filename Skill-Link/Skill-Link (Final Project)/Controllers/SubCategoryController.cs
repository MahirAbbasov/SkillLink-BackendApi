using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.SubCategory;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class SubCategoryController : ControllerBase
    {
        private readonly ISubCategoryService _subCategoryService;
        public SubCategoryController(ISubCategoryService subCategoryService)
        {
            _subCategoryService = subCategoryService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SubCategoryCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var newData=await _subCategoryService.CreateAsync(request);
            return Ok(newData);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var datas = await _subCategoryService.GetAllAsync();
            return Ok(datas);
        }
       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _subCategoryService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("{categoryId}")]
        public async Task<IActionResult> GetSubCategoriesByCategoryId([FromRoute] int categoryId)
        {
            var datas = await _subCategoryService.GetSubCategoryByCategoryId(categoryId);
            return Ok(datas);
        }

    }
}
