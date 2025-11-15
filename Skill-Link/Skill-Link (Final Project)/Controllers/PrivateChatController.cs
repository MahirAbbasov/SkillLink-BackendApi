using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.PrivateChat;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class PrivateChatController : ControllerBase
    {
        private readonly IPrivateChatService _privateChatService;
        public PrivateChatController(IPrivateChatService privateChatService)
        {
            _privateChatService = privateChatService;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAll([FromRoute] string id)
        {
            var datas = await _privateChatService.GetAllMessageWithUser(id);
            return Ok(datas);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _privateChatService.Delete(id);
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PrivateChatCreateDto request)
        {
           int id= await _privateChatService.Create(request);
            return Ok(id);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PrivateChatUpdateDto request)
        {
            await _privateChatService.Update(id,request);
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetExistUsers()
        {
            var datas=await _privateChatService.GetExistUsers();
            return Ok(datas);
        }
    }
}
