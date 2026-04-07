using Core.DataAccess.Concrete;
using DAL.Abstract;
using DAL.Database;
using Entities.TableModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Concrete
{
    public class CityDal : BaseRepository<City, ApplicationDbContext>, ICityDal
    {
        public CityDal(ApplicationDbContext context) : base(context)
        {
        }
    }
}
