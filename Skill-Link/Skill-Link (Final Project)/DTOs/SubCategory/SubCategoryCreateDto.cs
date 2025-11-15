using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.DTOs.SubCategory
{
    public class SubCategoryCreateDto
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
    }
    public class SubCategoryCreateDtoValidator : AbstractValidator<SubCategoryCreateDto>
    {
        public SubCategoryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name can`t be empty");
            RuleFor(x => x.CategoryId).NotNull().NotEmpty().WithMessage("Category can`t be empty");

        }
    }
}
