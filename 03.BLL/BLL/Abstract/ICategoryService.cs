using Core.Result.Abstract;
using Entities.DataTransferObjects.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface ICategoryService
    {
        IDataResult<List<CategoryListDTO>> GetAll();
        IResult Add(CategoryAddDTO dto);
        IResult Update(CategoryUpdateDTO dto);
        IResult Delete(int id);
        CategoryUpdateDTO GetById(int id);
        
    }
}
