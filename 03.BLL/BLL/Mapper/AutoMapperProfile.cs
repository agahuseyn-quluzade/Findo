// Problem 12, 13, 14 Həll: Bütün missing mappings əlavə edildi
//
// Nə əlavə edildi:
//   • Ad → AdListDTO          — ImageUrl (AdImages[0]), CityName, CategoryName
//   • Ad → AdDetailDTO        — Images (AdImages → List<string>), UserFullName, CityName, CategoryName
//   • Favorite → AdListDTO    — Ad navigation ilə flatten edil
//   • City → CityListDTO      — Problem 8 üçün
//   • ReportAddDTO → Report   — Problem 9 üçün
//
// Nə silindi:
//   • "using static System.Runtime.InteropServices.JavaScript.JSType" — istifadə edilmiyordu, warning verir

using AutoMapper;
using Entities.DataTransferObjects.Ad;
using Entities.DataTransferObjects.Category;
using Entities.DataTransferObjects.City;
using Entities.DataTransferObjects.Report;
using Entities.DataTransferObjects.User;
using Entities.TableModels;
using Entities.TableModels.Membership;
using System.Linq;

namespace BLL.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ─── Ad Mappings ─────────────────────────────────────────────
            // Ad → AdListDTO
            // ImageUrl: AdImages collection-dan ilk şəkili al
            // CityName / CategoryName: navigation property-dan string al
            CreateMap<Ad, AdListDTO>()
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.MapFrom(src => src.AdImages != null && src.AdImages.Any()
                        ? src.AdImages.First().ImageUrl
                        : null))

                .ForMember(dest => dest.CityName,
                    opt => opt.MapFrom(src => src.City != null ? src.City.Name : null))
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

            // Ad → AdDetailDTO
            // Images: bütün AdImage URL-larını List<string>-a dönüştür
            // UserFullName: User navigation property-dan
            CreateMap<Ad, AdDetailDTO>()
                .ForMember(dest => dest.Images,
                    opt => opt.MapFrom(src => src.AdImages != null
                        ? src.AdImages.Select(i => i.ImageUrl).ToList()
                        : null))
                .ForMember(dest => dest.UserFullName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.CityName,
                    opt => opt.MapFrom(src => src.City != null ? src.City.Name : null))
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

            // DTO → Ad (Create / Update üçün)
            CreateMap<AdAddDTO, Ad>();
            CreateMap<AdUpdateDTO, Ad>();

            // ─── Favorite → AdListDTO ────────────────────────────────────
            // FavoriteManager.GetUserFavorites() → List<Favorite> → List<AdListDTO>
            // Favorite-nin Ad navigation property ilə flatten et
            CreateMap<Favorite, AdListDTO>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Ad != null ? src.Ad.Id : 0))
                .ForMember(dest => dest.Title,
                    opt => opt.MapFrom(src => src.Ad != null ? src.Ad.Title : null))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.Ad != null ? src.Ad.Price : 0m))
                .ForMember(dest => dest.CityName,
                    opt => opt.MapFrom(src => src.Ad.City != null ? src.Ad.City.Name : null))
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Ad.Category != null ? src.Ad.Category.Name : null))
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.MapFrom(src => src.Ad.AdImages != null && src.Ad.AdImages.Any()
                        ? src.Ad.AdImages.First().ImageUrl
                        : null));

            // ─── Category Mappings ───────────────────────────────────────
            CreateMap<Category, CategoryListDTO>();
            CreateMap<CategoryAddDTO, Category>();
            CreateMap<CategoryUpdateDTO, Category>();

            // ─── City Mapping — Problem 8 üçün ──────────────────────────
            CreateMap<City, CityListDTO>();

            // ─── Report Mapping — Problem 9 üçün ────────────────────────
            CreateMap<ReportAddDTO, Report>();

            // ─── User Mapping ────────────────────────────────────────────
            CreateMap<AppUser, UserProfileDTO>();
        }
    }
}

