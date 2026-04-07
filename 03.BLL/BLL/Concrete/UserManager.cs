// Problem 6d Həll: NotImplementedException sync GetProfile silindi
// Async GetProfileAsync və UpdateProfileAsync saxayıldı — bunlar düzgün implement edilmiş

using AutoMapper;
using BLL.Abstract;
using Core.Result.Abstract;
using Core.Result.Concrete;
using Entities.DataTransferObjects.User;
using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace BLL.Concrete
{
    public class UserManager : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<UserManager> _logger;

        public UserManager(
            UserManager<AppUser> userManager,
            IMapper mapper,
            ILogger<UserManager> logger)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IDataResult<UserProfileDTO>> GetProfileAsync(int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return new ErrorDataResult<UserProfileDTO>("İstifadəçi tapılmadı");

            var dto = _mapper.Map<UserProfileDTO>(user);
            return new SuccessDataResult<UserProfileDTO>(dto);
        }

        public async Task<IResult> UpdateProfileAsync(UserProfileDTO dto, int userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return new ErrorResult("İstifadəçi tapılmadı");

            _mapper.Map(dto, user);

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogWarning("User update failed: {Errors}",
                    string.Join(",", result.Errors));
                return new ErrorResult("Profil yenilənmədi");
            }

            return new SuccessResult("Profil yeniləndi");
        }
    }
}
