using AutoMapper;
using BLL.Abstract;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using Entities.DataTransferObjects.Ad;
using Entities.TableModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Concrete
{
    public class FavoriteManager : IFavoriteService
    {
        private readonly IFavoriteDal _favoriteDal;
        private readonly IMapper _mapper;

        public FavoriteManager(IFavoriteDal favoriteDal, IMapper mapper)
        {
            _favoriteDal = favoriteDal;
            _mapper = mapper;
        }

        public IDataResult<List<AdListDTO>> GetUserFavorites(int userId)
        {
            var favorites = _favoriteDal.GetUserFavorites(userId);
            return new SuccessDataResult<List<AdListDTO>>(
                _mapper.Map<List<AdListDTO>>(favorites)
            );
        }

        public IResult Add(int userId, int adId)
        {
            if (_favoriteDal.GetAll(f => f.UserId == userId && f.AdId == adId).Any())
            {
                return new ErrorResult("Bu elan artıq favoritlərdə mövcuddur");
            }

            _favoriteDal.Add(new Favorite { UserId = userId, AdId = adId });
            return new SuccessResult("Favoriyə əlavə olundu");
        }

        public IResult Remove(int favoriteId)
        {
            var fav = _favoriteDal.GetById(favoriteId);
            _favoriteDal.Delete(fav);
            return new SuccessResult("Favoridən çıxarıldı");
        }
    }
}
