using Core.Result.Abstract;
using Entities.DataTransferObjects.Report;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{

    public interface IReportService
    {
        IResult Add(ReportAddDTO dto, int userId);
    }
    //public interface IReportService
    //{
    //    IResult Add(Report report);
    //}
}
