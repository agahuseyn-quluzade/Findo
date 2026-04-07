using Core.DataAccess.Concrete;
using DAL.Abstract;
using DAL.Database;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Concrete
{
    public class ReportDal : BaseRepository<Report, ApplicationDbContext>, IReportDal
    {
        private readonly ApplicationDbContext _context;

        public ReportDal(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
