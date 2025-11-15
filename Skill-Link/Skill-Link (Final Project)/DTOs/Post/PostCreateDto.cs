using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.DTOs.Post
{
    public class PostCreateDto
    {
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile MediaUrl { get; set; }
    }
    public class PostCreateDtoValidator : AbstractValidator<PostCreateDto>
    {
        public PostCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotNull().NotEmpty().WithMessage("Title can`t be empty");
            RuleFor(x => x.Description).NotNull().NotEmpty().WithMessage("Description can`t be empty");
            RuleFor(x => x.MediaUrl).NotNull().NotEmpty().WithMessage("Media can`t be empty");
            RuleFor(x => x.CategoryId).NotNull().NotEmpty().WithMessage("Category can`t be empty");

        }
    }
}
