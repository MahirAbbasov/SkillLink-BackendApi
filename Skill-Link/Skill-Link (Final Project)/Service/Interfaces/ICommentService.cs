using Service.DTOs.Comment;
using Skill_Link__Final_Project_.DTOs.Comment;

namespace Skill_Link__Final_Project_.Service.Interfaces
{
    public interface ICommentService
    {
        Task CreateAsync(CommentCreateDto dto);
        Task UpdateAsync(int id,CommentUpdateDto dto);
        Task DeleteAsync(int id);
        Task HiddenOrUnHidden(int id);

    }
}
