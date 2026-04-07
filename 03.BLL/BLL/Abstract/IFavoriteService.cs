using Core.Result.Abstract;
using Entities.DataTransferObjects.Ad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface IFavoriteService
    {
        IDataResult<List<AdListDTO>> GetUserFavorites(int userId);
        IResult Add(int userId, int adId);
        IResult Remove(int favoriteId);
    }
}
