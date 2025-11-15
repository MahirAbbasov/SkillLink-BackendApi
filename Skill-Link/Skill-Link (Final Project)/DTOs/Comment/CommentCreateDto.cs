using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.DTOs.Comment
{
    public class CommentCreateDto
    {
        public int PostId { get; set; }
        public string Text { get; set; }
    }
    public class CommentCreateDtoValidator : AbstractValidator<CommentCreateDto>
    {
        public CommentCreateDtoValidator()
        {
            RuleFor(x => x.Text).NotNull().NotEmpty().WithMessage("Text can`t be empty");
            RuleFor(x => x.PostId).NotNull().NotEmpty().WithMessage("Post can`t be empty");


        }
    }
}
