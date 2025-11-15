using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize(Roles ="SuperAdmin,Admin,Member")]
    public class LikeController : ControllerBase
    {
        private readonly ILikeService _likeService;
        public LikeController(ILikeService likeService)
        {
            _likeService = likeService;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePostLike([FromRoute] int id)
        {
           await _likeService.DeletePostLikeAsync(id);
            return Ok();
        }
        [HttpPost("{postId}")]
        public async Task<IActionResult> CreatePostLike([FromRoute] int postId)
        {
            await _likeService.CreatePostLikeAsync(postId);
            return CreatedAtAction(nameof(CreatePostLike) ,"Created");
        }
        [HttpGet("{postId}")]
        public async Task<IActionResult> GetAllLiker([FromRoute] int postId)
        {
            var likers = await _likeService.GetAllLiker(postId);
            return Ok(likers);
        }
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteCommentLike([FromRoute] int commentId)
        {
            await _likeService.DeleteCommentLikeAsync(commentId);
            return NoContent();
        }
        [HttpPost("{commentId}")]
        public async Task<IActionResult> CreateCommentLike([FromRoute] int commentId)
        {
            await _likeService.CreateCommentLikeAsync(commentId);
            return CreatedAtAction(nameof(CreateCommentLike), "Created");
        }
        [HttpGet("{postId}")]
        public async Task<IActionResult> GetAllLikersByPostId([FromRoute] int postId)
        {
            var datas = await _likeService.GetAllLikersByPostId(postId);
            return Ok(datas);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllLikerByCommentId([FromRoute] int id)
        {
            var datas=await _likeService.GetAllLikerByCommentId(id);
            return Ok(datas);
        }
    }
}
