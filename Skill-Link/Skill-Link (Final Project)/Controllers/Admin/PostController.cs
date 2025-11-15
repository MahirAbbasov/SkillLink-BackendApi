using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers.Admin
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="Admin,SuperAdmin")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostController(IPostService postService)
        {
            _postService = postService;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostForAdmin([FromRoute] int id)
        {
            var data=await _postService.GetPostForAdmin(id);
            return Ok(data);
        }
    }
}
