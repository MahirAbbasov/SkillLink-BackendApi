using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.Specialization
{
    public class SpecializationUpdateDto
    {
        public string NewName { get; set; }
    }
    public class SpecializationUpdateDtoValidator : AbstractValidator<SpecializationUpdateDto>
    {
        public SpecializationUpdateDtoValidator()
        {
            RuleFor(x => x.NewName).NotNull().NotEmpty().WithMessage("Name can`t be empty");
        }
    }
}
