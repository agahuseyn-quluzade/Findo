using Core.Result.Abstract;
using Entities.DataTransferObjects.Ad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface IAdService
    {
        IDataResult<List<AdListDTO>> GetAdList();
        IDataResult<AdDetailDTO> GetById(int id);
        IResult Add(AdAddDTO dto);
        IResult Update(AdUpdateDTO dto, int currentUserId, bool isAdmin);
        IResult Delete(int adId, int currentUserId, bool isAdmin);
    }
}
