using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.DataAccess.Abstract;
using Entities.TableModels;

namespace DAL.Abstract
{
    public interface ICategoryDal : IBaseRepository<Category>
    {
        Category GetById(int id);
        List<Category> GetWithSubCategories();

    }
}
