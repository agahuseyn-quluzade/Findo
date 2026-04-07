using DAL.Database;
using Entities.TableModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FindoMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔓 PUBLIC HOME – ONLY ACTIVE ADS
        public IActionResult Index(string? search, int? categoryId)
{
    var ads = _context.Ads
        .Where(a =>
            a.IsApproved &&
            a.IsActive &&
            a.Deleted == 0);

    // 🔍 SEARCH
    if (!string.IsNullOrEmpty(search))
    {
        ads = ads.Where(a =>
            a.Title.Contains(search) ||
            a.Description.Contains(search));
    }

    // 📂 CATEGORY FILTER
    if (categoryId.HasValue)
    {
        ads = ads.Where(a => a.CategoryId == categoryId.Value);
    }

    ViewBag.Categories = _context.Categories.ToList();
    ViewBag.SelectedCategory = categoryId;

    return View(ads
        .Include(a => a.AdImages)
        .Include(a => a.User)
        .OrderByDescending(a => a.CreatedDate)
        .ToList());
}

    }
}
