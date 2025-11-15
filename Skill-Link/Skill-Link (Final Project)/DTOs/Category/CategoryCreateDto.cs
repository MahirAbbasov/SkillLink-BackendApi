using FluentValidation;
using Service.DTOs.Account;

namespace Skill_Link__Final_Project_.DTOs.Category
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
    }
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        public CategoryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name can`t be empty");
        }
    }
}
