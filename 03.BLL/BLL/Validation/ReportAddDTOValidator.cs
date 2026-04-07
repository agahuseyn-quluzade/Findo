using Entities.DataTransferObjects.Report;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Validation
{
    public class ReportAddDTOValidator : AbstractValidator<ReportAddDTO>
    {
        public ReportAddDTOValidator()
        {
            RuleFor(x => x.AdId)
                .GreaterThan(0);

            RuleFor(x => x.Reason)
                .NotEmpty()
                .MinimumLength(5);
        }
    }
}
