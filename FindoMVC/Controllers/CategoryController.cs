using BLL.Abstract;
using Entities.DataTransferObjects.Category;
using Microsoft.AspNetCore.Mvc;

namespace FindoMVC.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // CATEGORY LIST
        [HttpGet]
        public IActionResult Index()
        {
            var result = _categoryService.GetAll();

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message;
                return View(new List<CategoryListDTO>());
            }

            return View(result.Data);
        }


        //[HttpGet]
        //[Route("Category/Detail/{id}")]
        //public IActionResult Detail(int id)
        //{
        //    var result = _categoryService.GetById(id);
        //    if (!result.IsSuccess)
        //    {
        //        TempData["Error"] = result.Message;
        //        return RedirectToAction("Index");
        //    }

        //    // GetById IResult qaytarır, IDataResult deyil. 
        //    // Bu səbəbdən interfeysi dəyişmək və ya CategoryGetDTO yaratmaq lazımdır
        //    // Əgər GetById metodu kateqoriyanın özünü qaytarmalıdırsa:
        //    return RedirectToAction("Edit", new { id = id });
        //}

        //[HttpGet]
        //public IActionResult Add()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Add(CategoryAddDTO category)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(category);
        //    }

        //    var result = _categoryService.Add(category);
        //    if (!result.IsSuccess)
        //    {
        //        TempData["Error"] = result.Message;
        //        return View(category);
        //    }

        //    TempData["Success"] = "Kateqoriya uğurla əlavə edildi";
        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    if (id <= 0)
        //    {
        //        TempData["Error"] = "Yanlış kateqoriya ID-si";
        //        return RedirectToAction("Index");
        //    }

        //    // GetById metodu IResult qaytarır, Data yoxdur.
        //    // Bu səbəbdən CategoryManager-də GetById metodunu düzəltmək lazımdır
        //    // Ya da burada CategoryUpdateDTO üçün View yaratmalıyıq

        //    // Müvəqqəti həll: View'a boş DTO göndəririk, dəyərləri JavaScript ilə dolduracağıq
        //    var categoryDto = new CategoryUpdateDTO { Id = id };
        //    return View(categoryDto);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(CategoryUpdateDTO category)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(category);
        //    }

        //    var result = _categoryService.Update(category);
        //    if (!result.IsSuccess)
        //    {
        //        TempData["Error"] = result.Message;
        //        return View(category);
        //    }

        //    TempData["Success"] = "Kateqoriya uğurla yeniləndi";
        //    return RedirectToAction("Index");
        //}

        //[HttpGet]
        //public IActionResult Delete(int id)
        //{
        //    if (id <= 0)
        //    {
        //        TempData["Error"] = "Yanlış kateqoriya ID-si";
        //        return RedirectToAction("Index");
        //    }

        //    var result = _categoryService.Delete(id);
        //    if (!result.IsSuccess)
        //    {
        //        TempData["Error"] = result.Message;
        //    }
        //    else
        //    {
        //        TempData["Success"] = "Kateqoriya uğurla silindi";
        //    }

        //    return RedirectToAction("Index");
        //}
    }
}