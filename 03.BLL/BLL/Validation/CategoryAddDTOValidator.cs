using Entities.TableModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Validation
{
    public class CategoryAddDTOValidator : AbstractValidator<Category>
    {
        public CategoryAddDTOValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kateqoriya adı boş ola bilməz")
            .MinimumLength(3)
            .MaximumLength(100)
            .WithMessage("Kateqoriya adı 3 ilə 100 simvol arasında olmalıdır");
        }
    }
}
