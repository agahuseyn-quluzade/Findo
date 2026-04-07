using Core.Result.Abstract;
using Entities.DataTransferObjects.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{

    public interface IUserService
    {
        Task<IDataResult<UserProfileDTO>> GetProfileAsync(int userId);
        Task<IResult> UpdateProfileAsync(UserProfileDTO dto, int userId);
    }
    //public interface IUserService
    //{
    //    IDataResult<UserProfileDTO> GetProfile(int userId);
    //}
}
