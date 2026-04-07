using BLL.Abstract;
using Entities.DataTransferObjects.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // LIST + SEARCH + PAGINATION
    public IActionResult Index(string search, int page = 1)
    {
        var result = _categoryService.GetAll();

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Message;
            return View(new List<CategoryListDTO>());
        }

        var data = result.Data.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            data = data.Where(x => x.Name.Contains(search));

        int pageSize = 5;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(data.Count() / (double)pageSize);
        ViewBag.Search = search;

        var pagedData = data
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return View(pagedData);
    }

    // ADD
    public IActionResult Add()
    {
        return View("Form", new CategoryAddDTO());
    }

    [HttpPost]
    public IActionResult Add(CategoryAddDTO dto)
    {
        if (!ModelState.IsValid)
            return View("Form", dto);

        _categoryService.Add(dto);
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    public IActionResult Update(int id)
    {
        var dto = _categoryService.GetById(id);
        if (dto == null)
            return NotFound();

        return View("Form", dto);
    }

    [HttpPost]
    public IActionResult Update(CategoryUpdateDTO dto)
    {
        if (!ModelState.IsValid)
            return View("Form", dto);

        _categoryService.Update(dto);
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _categoryService.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}
