using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.DataAccess.Abstract;
using Entities.TableModels;

namespace DAL.Abstract
{
    public interface IFavoriteDal : IBaseRepository<Favorite>
    {
        Favorite GetById(int favoriteId);
        List<Favorite> GetUserFavorites(int userId);
    }
}
