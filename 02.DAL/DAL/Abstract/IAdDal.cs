using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.DataAccess.Abstract;
using Entities.TableModels;

namespace DAL.Abstract
{
    public interface IAdDal : IBaseRepository<Ad>
    {
        List<Ad> GetAdList();   // Category + City ilə
        Ad GetByIdWithRelations(int id);
        Ad GetAdWithDetails(int id); // Images + User + Category + City ilə
        Ad GetById(int id);
    }
}
