using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Category;

namespace Skill_Link__Final_Project_.DTOs.Specialization
{
    public class SpecializationCreateDto
    {
        public string Name { get; set; }
    }
    public class SpecializationCreateDtoValidator : AbstractValidator<SpecializationCreateDto>
    {
        public SpecializationCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name can`t be empty");
        }
    }
}
