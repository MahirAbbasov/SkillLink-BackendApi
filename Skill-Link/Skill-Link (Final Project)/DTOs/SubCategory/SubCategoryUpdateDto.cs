using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.SubCategory
{
    public class SubCategoryUpdateDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string  Name { get; set; }
    }
    public class SubCategoryUpdateDtoValidator : AbstractValidator<SubCategoryUpdateDto>
    {
        public SubCategoryUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name can`t be empty");
            RuleFor(x => x.CategoryId).NotNull().NotEmpty().WithMessage("Category can`t be empty");

        }
    }
}
