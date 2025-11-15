using FluentValidation;
using Skill_Link__Final_Project_.DTOs.Comment;

namespace Skill_Link__Final_Project_.DTOs.Account
{
    public class UpdateUserDto
    {
        public string FullName { get; set; }
        public int? SpecializationId { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
    public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserDtoValidator()
        {
            RuleFor(x => x.FullName).NotNull().NotEmpty().WithMessage("FullName can`t be empty");
        }
    }
}
