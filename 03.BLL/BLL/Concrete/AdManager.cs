// Problem 10a Həll: AdManager.Add() və Update()-da validator çağrıldı
//
// Əvvəl: validator heç çağrılmırdı → invalid data DB-ya yaza bilirdi
// İndiki: Map edib, validate et, ancak sonra Dal-a ver

using AutoMapper;
using BLL.Abstract;
using BLL.Validation;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using Entities.DataTransferObjects.Ad;
using Entities.TableModels;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Concrete
{
    public class AdManager : IAdService
    {
        private readonly IAdDal _adDal;
        private readonly IMapper _mapper;

        public AdManager(IAdDal adDal, IMapper mapper)
        {
            _adDal = adDal;
            _mapper = mapper;
        }

        public IDataResult<List<AdListDTO>> GetAdList()
        {
            var ads = _adDal.GetAdList();
            var dto = _mapper.Map<List<AdListDTO>>(ads);
            return new SuccessDataResult<List<AdListDTO>>(dto);
        }

        public IDataResult<AdDetailDTO> GetById(int id)
        {
            var ad = _adDal.GetAdWithDetails(id);

            if (ad == null)
                return new ErrorDataResult<AdDetailDTO>("Elan tapılmadı");

            var dto = new AdDetailDTO
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,

                CategoryName = ad.Category?.Name,
                CityName = ad.City?.Name,

                UserFullName = ad.User.FullName,

                Images = ad.AdImages
                    .Select(i => "/uploads/ads/" + i.ImageUrl)
                    .ToList()
            };

            return new SuccessDataResult<AdDetailDTO>(dto);
        }



        public IResult Add(AdAddDTO dto)
        {
            var ad = _mapper.Map<Ad>(dto);

          
            // Validasyon — validator create et və check et
            var validator = new AdAddDTOValidator();
            var validationResult = validator.Validate(dto);
            if (!validationResult.IsValid)
                return new ErrorResult(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            _adDal.Add(ad);
            return new SuccessResult("Elan əlavə olundu");
        }

        public IResult Update(AdUpdateDTO dto, int currentUserId, bool isAdmin)
        {
            var ad = _adDal.GetById(dto.Id);

            if (ad == null)
                return new ErrorResult("Elan tapılmadı");

            if (!isAdmin && ad.UserId != currentUserId)
                return new ErrorResult("Bu elanı yeniləmək icazəniz yoxdur");

            _mapper.Map(dto, ad);

            var validator = new AdUpdateDTOValidator();
            var validationResult = validator.Validate(dto);

            if (!validationResult.IsValid)
                return new ErrorResult(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            _adDal.Update(ad);
            return new SuccessResult("Elan yeniləndi");
        }



        public IResult Delete(int adId, int currentUserId, bool isAdmin)
        {
            var ad = _adDal.GetById(adId);

            if (ad == null)
                return new ErrorResult("Elan tapılmadı");

            if (!isAdmin && ad.UserId != currentUserId)
                return new ErrorResult("Bu əməliyyata icazə yoxdur");

            _adDal.Delete(ad);
            return new SuccessResult("Elan silindi");
        }
    }
}
