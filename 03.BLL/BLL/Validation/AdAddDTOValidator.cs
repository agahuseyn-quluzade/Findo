using Entities.DataTransferObjects.Ad;
using Entities.TableModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace BLL.Validation
{


    public class AdAddDTOValidator : AbstractValidator<AdAddDTO>
    {
        public AdAddDTOValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlıq boş ola bilməz")
                .MinimumLength(5).WithMessage("Başlıq minimum 5 simvol olmalıdır")
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıqlama boş ola bilməz")
                .MinimumLength(10);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Qiymət 0-dan böyük olmalıdır");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Kateqoriya seçilməlidir");

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("Şəhər seçilməlidir");
        }
    }

}
