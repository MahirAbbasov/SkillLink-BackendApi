using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.DTOs.Account
{
    public class AddOrDeleteRoleDto
    {
        public string Id { get; set; }
        public string Role { get; set; }
    }

    public class AddRoleToUserDtoValidator : AbstractValidator<AddOrDeleteRoleDto>
    {
        public AddRoleToUserDtoValidator()
        {
            RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("Id can`t be empty");
            RuleFor(x => x.Role).NotNull().NotEmpty().WithMessage("role can`t be empty");
        }
    }
}
