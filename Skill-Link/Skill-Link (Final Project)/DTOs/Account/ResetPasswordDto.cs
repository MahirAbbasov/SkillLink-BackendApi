using FluentValidation;
using Service.DTOs.Account;

namespace Skill_Link__Final_Project_.DTOs.Account
{
    public class ResetPasswordDto
    {
        public string Email { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }
    public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
    {
        public ResetPasswordDtoValidator()
        {
            RuleFor(p => p.NewPassword).NotNull().NotEmpty().WithMessage("Password cant`t be empty");
        }
    }
}
