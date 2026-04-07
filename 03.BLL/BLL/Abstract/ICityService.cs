using Core.Result.Abstract;
using Entities.DataTransferObjects.City;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{

    public interface ICityService
    {
        IDataResult<List<CityListDTO>> GetAll();
    }
    //public interface ICityService
    //{
    //    IDataResult<List<City>> GetAll();
    //}
}
