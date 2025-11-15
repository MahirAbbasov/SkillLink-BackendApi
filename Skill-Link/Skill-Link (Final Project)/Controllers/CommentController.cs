using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Skill_Link__Final_Project_.DTOs.Comment;
using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;
        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }
     
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int? id)
        {
            if (id == null) return BadRequest("Comment notfound");
            await _commentService.DeleteAsync((int)id);
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CommentCreateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
             await _commentService.CreateAsync(request);
            return CreatedAtAction(nameof(Create),"Created");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CommentUpdateDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _commentService.UpdateAsync(id, request);
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> HiddenOrUnHidden([FromRoute] int id)
        {
            await _commentService.HiddenOrUnHidden(id);
            return Ok();
        }
    }
}
