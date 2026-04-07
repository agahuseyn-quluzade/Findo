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
    public class AdDal
        : BaseRepository<Ad, ApplicationDbContext>, IAdDal
    {
        private readonly ApplicationDbContext _context;

        public AdDal(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Elan siyahısı (Category + City)
       

        public List<Ad> GetAdList()
        {
            return _context.Ads
                .Include(x => x.Category)
                .Include(x => x.City)
                .Where(x => x.Deleted == 0)
                .ToList();
        }

        public Ad GetAdWithDetails(int id)
        {
            return _context.Ads
                .Include(a => a.AdImages)
                .Include(a => a.User)
                .Include(a => a.Category)
                .Include(a => a.City)
                .FirstOrDefault(a => a.Id == id);
        }
        // GetById — AdManager.Delete() tərəfindən çağrılır
        // Soft delete filtri ilə aktiv elanı tapır
        public Ad GetById(int id)
        {
            return _context.Ads
                .FirstOrDefault(a => a.Id == id && a.Deleted == 0);
        }


        public Ad GetByIdWithRelations(int id)
        {
            var result =
                from ad in _context.Ads
                join category in _context.Categories
                    on ad.CategoryId equals category.Id
                join city in _context.Cities
                    on ad.CityId equals city.Id
                where ad.Id == id && ad.Deleted == 0
                select new Ad
                {
                    Id = ad.Id,
                    Title = ad.Title,
                    Description = ad.Description,
                    Price = ad.Price,
                    CategoryId = ad.CategoryId,
                    CityId = ad.CityId,
                    Category = category,
                    City = city
                };

            return result.FirstOrDefault();
        }
    }
}
