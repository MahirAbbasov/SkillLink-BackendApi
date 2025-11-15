using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.PrivateChat
{
    public class PrivateChatUpdateDto
    {
        public string Message { get; set; }
    }
    public class PrivateChatUpdateDtoValidator : AbstractValidator<PrivateChatUpdateDto>
    {
        public PrivateChatUpdateDtoValidator()
        {
            RuleFor(x => x.Message).NotNull().NotEmpty().WithMessage("Message can`t be empty");
        }
    }
}
