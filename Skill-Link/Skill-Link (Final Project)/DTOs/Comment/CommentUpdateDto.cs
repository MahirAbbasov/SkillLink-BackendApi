using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.DTOs.Comment
{
    public class CommentUpdateDto
    {
        public string NewText { get; set; }
        public int PostId { get; set; }
    }
    public class CommentUpdateDtoValidator : AbstractValidator<CommentUpdateDto>
    {
        public CommentUpdateDtoValidator()
        {
            RuleFor(x => x.NewText).NotNull().NotEmpty().WithMessage("Text can`t be empty");
            RuleFor(x => x.PostId).NotNull().NotEmpty().WithMessage("Post can`t be empty");

        }
    }
}
