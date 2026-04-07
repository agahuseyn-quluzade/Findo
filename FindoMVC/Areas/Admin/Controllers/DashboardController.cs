using DAL.Database;
using FindoMVC.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindoMVC.Areas.Admin.Controllers
{
 
    [Area("Admin")]
    [Authorize( Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardVM vm = new DashboardVM
            {
                TotalAds = _context.Ads.Count(),
                TotalUsers = _context.Users.Count(),
                TotalFavorites = _context.Favorites.Count(),
                TotalReports = _context.Reports.Count(),

                LatestAds = _context.Ads
                    .OrderByDescending(a => a.Id)
                    .Take(5)
                    .Include(a => a.Category)
                    .ToList(),

                CategoryNames = _context.Categories
                    .Select(c => c.Name)
                    .ToList(),

                AdsPerCategory = _context.Categories
                    .Select(c => c.Ads.Count)
                    .ToList(),

                FavoriteAdTitles = _context.Ads
                    .Where(a => a.Favorites.Any())
                    .Select(a => a.Title)
                    .Take(5)
                    .ToList(),

                FavoriteCounts = _context.Ads
                    .Where(a => a.Favorites.Any())
                    .Select(a => a.Favorites.Count)
                    .Take(5)
                    .ToList()
            };

            return View(vm);
        }
    }
}
