using Entities.DataTransferObjects.Auth;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Validation
{
    public class UserRegisterDTOValidator : AbstractValidator<RegisterDTO>
    {
        public UserRegisterDTOValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MinimumLength(3);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6)
                .WithMessage("Şifrə minimum 6 simvol olmalıdır");

            RuleFor(x => x.Password)
                .Equal(x => x.Password)
                .WithMessage("Şifrələr uyğun gəlmir");
        }
    }
}
