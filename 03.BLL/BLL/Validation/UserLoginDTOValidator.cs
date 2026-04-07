using Entities.TableModels.Membership;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Validation
{
    public class UserLoginDTOValidator : AbstractValidator<AppUser>
    {
        public UserLoginDTOValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            RuleFor(x => x.Password)
            .NotEmpty();RuleFor(x => x.PasswordHash).NotEmpty().MinimumLength(6);
            

        }
    }
}