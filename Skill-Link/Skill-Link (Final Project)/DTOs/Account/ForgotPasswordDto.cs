using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.Account
{
    public class ForgotPasswordDto
    {
        public string  Email { get; set; }
    }
    public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
    {
        public ForgotPasswordDtoValidator()
        {
            RuleFor(p => p.Email).NotNull().NotEmpty().WithMessage("Email cant`t be empty");
        }
    }
}
