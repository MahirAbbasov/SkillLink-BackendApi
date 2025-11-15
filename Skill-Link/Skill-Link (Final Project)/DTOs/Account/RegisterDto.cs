using FluentValidation;

namespace Service.DTOs.Account
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public int? SpecializationId { get; set; }
    }

    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FullName).NotNull().NotEmpty().WithMessage("FullName can`t be empty");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Email address format is wrong").NotNull().NotEmpty().WithMessage("Email is required.");
            RuleFor(p=>p.Password).NotNull().NotEmpty().WithMessage("Password cant`t be empty");
            RuleFor(p=>p.UserName).NotNull().NotEmpty().WithMessage("Username cant`t be empty");
            




        }
    }
}
