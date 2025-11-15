using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.Specialization;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class SpecializationController : ControllerBase
    {
        private  readonly ISpecializationService _specializationService;
        public SpecializationController(ISpecializationService specialization)
        {
            _specializationService = specialization;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var datas=await _specializationService.GetAll();
            return Ok(datas);
        }
      
       
       
    }
}
