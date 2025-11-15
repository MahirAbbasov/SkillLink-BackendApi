using FluentValidation;

namespace Skill_Link__Final_Project_.DTOs.UserReport
{
    public class UserReportCreateDto
    {
        public string ReportedUserId { get; set; }

        public string Reason { get; set; }

        public string? Note { get; set; }

        public string? RelatedCommentId { get; set; }

        public string? RelatedPostId { get; set; }

        public string TargetType { get; set; }
    }
    public class UserReportCreateDtoValidator : AbstractValidator<UserReportCreateDto>
    {
        public UserReportCreateDtoValidator()
        {
            RuleFor(x => x.ReportedUserId).NotNull().NotEmpty().WithMessage("The reported user cannot be empty!");
            RuleFor(x => x.Reason).NotNull().NotEmpty().WithMessage("The wrong reason was selected").MaximumLength(30);
            RuleFor(x => x.TargetType).NotNull().NotEmpty().WithMessage("The wrong target type was selected").MaximumLength(10);
            RuleFor(x => x.Note).MaximumLength(50);
            RuleFor(x=>x.Reason).NotNull().NotEmpty().WithMessage("Please add reason").MaximumLength(30);
        }

    }
}
