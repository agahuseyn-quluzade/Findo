using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.DataTransferObjects.Favorite;
namespace BLL.Validation
{
    public class FavoriteAddDTOValidator : AbstractValidator<FavoriteAddDTO>
    {
        public FavoriteAddDTOValidator()
        {
            RuleFor(x => x.AdId)
                .GreaterThan(0);
        }
    }
}
