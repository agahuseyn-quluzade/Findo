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
    public class FavoriteDal
        : BaseRepository<Favorite, ApplicationDbContext>, IFavoriteDal
    {
        private readonly ApplicationDbContext _context;

        public FavoriteDal(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // FavoriteManager.Remove() tərəfindən çağrılır
        // Yalnız favoriteId ilə tapır — UserId burada yoxdur
        public Favorite GetById(int favoriteId)
        {
            return _context.Favorites
                .FirstOrDefault(f => f.Id == favoriteId);
        }

        public List<Favorite> GetUserFavorites(int userId)
        {
            var result =
                from fav in _context.Favorites
                join ad in _context.Ads
                    on fav.AdId equals ad.Id
                where fav.UserId == userId && ad.Deleted == 0
                select new Favorite
                {
                    Id = fav.Id,
                    UserId = fav.UserId,
                    AdId = fav.AdId,
                    Ad = ad
                };

            return result.ToList();
        }
    }
}
