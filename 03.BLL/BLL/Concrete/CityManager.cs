// Problem 8 Həll (3/3): CityManager DTO ilə qaytarıldı

using AutoMapper;
using BLL.Abstract;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using Entities.DataTransferObjects.City;
using System.Collections.Generic;

namespace BLL.Concrete
{
    public class CityManager : ICityService
    {
        private readonly ICityDal _cityDal;
        private readonly IMapper _mapper;

        public CityManager(ICityDal cityDal, IMapper mapper)
        {
            _cityDal = cityDal;
            _mapper = mapper;
        }

        public IDataResult<List<CityListDTO>> GetAll()
        {
            var cities = _cityDal.GetAll();
            return new SuccessDataResult<List<CityListDTO>>(
                _mapper.Map<List<CityListDTO>>(cities));
        }
    }
}
