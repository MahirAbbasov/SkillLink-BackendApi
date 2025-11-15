using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class UserFollowController : ControllerBase
    {
        private readonly IUserFollowService _userFollowService;
        public UserFollowController(IUserFollowService userFollowService)
        {
            _userFollowService = userFollowService;
        }
        [HttpPost("{id}")]
        public async Task<IActionResult> Create([FromRoute] string id)
        {
            await _userFollowService.CreateAsync(id);
            return CreatedAtAction(nameof(Create), "Created");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("User notfound");
            await _userFollowService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllByUserIdFollower([FromRoute] string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("User notfound");
            var datas = await _userFollowService.GetAllByUserIdFollowers(id);
            return Ok(datas);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllByUserIdFollowing([FromRoute] string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("User notfound");
            var datas = await _userFollowService.GetAllByUserIdFollowings(id);
            return Ok(datas);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMyFollowing()
        {
            var datas = await _userFollowService.GetAllMyFollowing();
            return Ok(datas);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMyFollowers()
        {
            var datas = await _userFollowService.GetAllMyFollowers();
            return Ok(datas);

        }
    }
}
