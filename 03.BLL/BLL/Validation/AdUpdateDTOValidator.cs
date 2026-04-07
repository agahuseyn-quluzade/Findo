using Entities.DataTransferObjects.Ad;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class AdUpdateDTOValidator : AbstractValidator<AdUpdateDTO>
{
    public AdUpdateDTOValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Başlıq boş ola bilməz")
            .MaximumLength(200);

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Qiymət 0-dan böyük olmalıdır");

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(10)
            .WithMessage("Təsvir ən azı 10 simvol olmalıdır");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.CityId)
            .GreaterThan(0);
    }
}
