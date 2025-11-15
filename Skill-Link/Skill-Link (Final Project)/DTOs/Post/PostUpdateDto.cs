using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class PostUpdateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public IFormFile? NewMediaUrl { get; set; }
    }
    public class PostUpdateDtoValidator : AbstractValidator<PostUpdateDto>
    {
        public PostUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotNull().NotEmpty().WithMessage("Title can`t be empty");
            RuleFor(x => x.Description).NotNull().NotEmpty().WithMessage("Description can`t be empty");
        }
    }
}
