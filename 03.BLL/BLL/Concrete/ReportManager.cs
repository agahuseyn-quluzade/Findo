// Problem 9 Həll (3/3): ReportManager DTO qəbul edildə, UserId controller tərəfindən verilir

using AutoMapper;
using BLL.Abstract;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using Entities.DataTransferObjects.Report;
using Entities.TableModels;

namespace BLL.Concrete
{
    public class ReportManager : IReportService
    {
        private readonly IReportDal _reportDal;
        private readonly IMapper _mapper;

        public ReportManager(IReportDal reportDal, IMapper mapper)
        {
            _reportDal = reportDal;
            _mapper = mapper;
        }

        // userId Controller tərəfindən verilir:
        //   int userId = _userManager.GetUserId(User);
        //   _reportService.Add(dto, userId);
        public IResult Add(ReportAddDTO dto, int userId)
        {
            var report = _mapper.Map<Report>(dto);
            report.UserId = userId;

            _reportDal.Add(report);
            return new SuccessResult("Şikayət göndərildi");
        }
    }
}
