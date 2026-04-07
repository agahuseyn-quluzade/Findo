// Problem 10b Həll: CategoryManager.Add() və Update()-da validator çağrıldı

using AutoMapper;
using BLL.Abstract;
using BLL.Validation;
using Core.Result.Abstract;
using Core.Result.Concrete;
using DAL.Abstract;
using Entities.DataTransferObjects.Category;
using Entities.TableModels;
using System.Linq;
using System.Collections.Generic;

namespace BLL.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IMapper _mapper;

        public CategoryManager(ICategoryDal categoryDal, IMapper mapper)
        {
            _categoryDal = categoryDal;
            _mapper = mapper;
        }

        public IDataResult<List<CategoryListDTO>> GetAll()
        {
            var categories = _categoryDal.GetAll();
            return new SuccessDataResult<List<CategoryListDTO>>(
                _mapper.Map<List<CategoryListDTO>>(categories)
            );
        }

        public IResult Add(CategoryAddDTO dto)
        {
            var category = _mapper.Map<Category>(dto);

            // Validasyon
            var validator = new CategoryAddDTOValidator();
            var validationResult = validator.Validate(category);
            if (!validationResult.IsValid)
                return new ErrorResult(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            _categoryDal.Add(category);
            return new SuccessResult("Kateqoriya əlavə olundu");
        }

        public IResult Update(CategoryUpdateDTO dto)
        {
            var category = _mapper.Map<Category>(dto);

            // Validasyon
            var validator = new CategoryAddDTOValidator();
            var validationResult = validator.Validate(category);
            if (!validationResult.IsValid)
                return new ErrorResult(
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            _categoryDal.Update(category);
            return new SuccessResult("Kateqoriya yeniləndi");
        }


        public IResult Delete(int id)
        {
            var category = _categoryDal.GetById(id);
            if (category == null)
                return new ErrorResult("Kateqoriya tapılmadı");

            _categoryDal.Delete(category);
            return new SuccessResult("Kateqoriya silindi");
        }

        public CategoryUpdateDTO GetById(int id)
        {
            var category = _categoryDal.Get(c => c.Id == id);
            if (category == null)
                return null;

            return new CategoryUpdateDTO
            {
                Id = category.Id,
                Name = category.Name
            };
        }


    }
}
