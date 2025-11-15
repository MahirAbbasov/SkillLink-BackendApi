using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Skill_Link__Final_Project_.DTOs.Post;
using Skill_Link__Final_Project_.Service;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostController(IPostService postService)
        {
            _postService = postService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] PostCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _postService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Created");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] PostUpdateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
           var newPost= await _postService.UpdateAsync(id,request);
            return Ok(newPost);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAll([FromRoute] string id, [FromQuery] int? categoryId, [FromQuery] int? subCategoryId, [FromQuery] bool? isVideo, [FromQuery] int pageNumber, [FromQuery] int pageCount)
        {
            var data = await _postService.GetAllPostByUserIdAsync(id,categoryId,subCategoryId,isVideo,pageNumber,pageCount);
            return Ok(data);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _postService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("{postId}")]
        public async Task<IActionResult> GetPostFullData([FromRoute] int postId)
        {
            var post = await _postService.GetPostFullData(postId);
            return Ok(post);
        }
        [HttpGet]
        public async Task<IActionResult> GetFollowingPosts(int page = 1, int limit = 6)
        
        
        {
            var posts = await _postService.GetFollowingPosts(page, limit);
            return Ok(posts);
        }
        [HttpGet]
        public async Task<IActionResult> GetMyPosts([FromQuery]int page = 1,[FromQuery] int pageSize = 6)
        {
            var datas = await _postService.GetMyposts(page,pageSize);
            return Ok(datas);
        }
        [HttpGet]
        public async Task<IActionResult> ExplorePosts([FromQuery] int? category,[FromQuery] int? subCategory,[FromQuery] string? search,[FromQuery] int page = 1,[FromQuery] int pageSize = 10, [FromQuery] string mediaType = "")
        {
            var posts = await _postService.GetExplorePosts(category,subCategory,search,page,pageSize,mediaType);
            return Ok(posts);
        }
        [HttpGet]
        public async Task<IActionResult> GetLikedPostsAsync([FromQuery] int page, [FromQuery] int pageSize)
        {
            var posts = await _postService.GetLikedPostsAsync(page,pageSize);
            return Ok(posts);
        }
    }
}
