using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Post;

namespace Skill_Link__Final_Project_.DTOs.PrivateChat
{
    public class PrivateChatCreateDto
    {
        public string Message { get; set; }
        public string ReceiverId { get; set; }
    }
    public class PrivateChatCreateDtoValidator : AbstractValidator<PrivateChatCreateDto>
    {
        public PrivateChatCreateDtoValidator()
        {
            RuleFor(x => x.Message).NotNull().NotEmpty().WithMessage("Message can`t be empty");
            RuleFor(x => x.ReceiverId).NotNull().NotEmpty().WithMessage("Receiver can`t be empty");
        }
    }
}
