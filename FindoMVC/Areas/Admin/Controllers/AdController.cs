using BLL.Abstract;
using DAL.Database;
using Entities.DataTransferObjects.Ad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindoMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdController : Controller
    {
        private readonly IAdService _adService;
        private readonly ApplicationDbContext _context;


        public AdController(IAdService adService, ApplicationDbContext _context)
        {
            _adService = adService;
            this._context = _context;
        }

        public IActionResult Index()
        {
            var result = _adService.GetAdList();

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.Message;
                return View(new List<AdListDTO>());
            }

            return View(result.Data);
        }

        public IActionResult Detail(int id)
        {
            var result = _adService.GetById(id);
            if (!result.IsSuccess)
                return RedirectToAction("Index");

            return View(result.Data);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Admin olduğu üçün userId yoxlaması bypass
            var result = _adService.Delete(id, 0, true);
            return RedirectToAction("Index");
        }
        // 🔹 PENDING ADS
        public IActionResult Pending()
        {
            
            var ads = _context.Ads
                .Where(a =>
    a.IsApproved == false &&
    a.IsActive == false &&
    a.Deleted == 0)
                .Include(a => a.AdImages)
                .Include(a => a.Category)
                .ToList();

            return View(ads);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            var ad = _context.Ads.FirstOrDefault(a => a.Id == id);
            if (ad == null) return NotFound();

            ad.IsApproved = true;
            ad.IsActive = true;

            _context.SaveChanges();
            return RedirectToAction(nameof(Pending));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            var ad = _context.Ads.FirstOrDefault(a => a.Id == id);
            if (ad == null) return NotFound();

            ad.Deleted = 1;
            ad.IsActive = false;

            _context.SaveChanges();
            return RedirectToAction(nameof(Pending));
        }



    }

}

