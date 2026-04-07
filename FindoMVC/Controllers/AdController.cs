using BLL.Abstract;
using DAL.Database;
using Entities.DataTransferObjects.Ad;
using Entities.TableModels;
using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FindoMVC.Controllers
{
    public class AdController : Controller
    {
        private readonly IAdService _adService;
        private readonly ICategoryService _categoryService;
        private readonly ICityService _cityService;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;

        public AdController(
           IAdService adService,
           ICategoryService categoryService,
           ICityService cityService,
           UserManager<AppUser> userManager, IWebHostEnvironment env,
                    ApplicationDbContext context)
        {
            _adService = adService;
            _categoryService = categoryService;
            _cityService = cityService;
            _userManager = userManager;
            _env = env;
            _context = context;
        }

    // GET: /Ad
    [AllowAnonymous]
        public IActionResult Index()
        {
            var result = _adService.GetAdList();

            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Message;
                return View(new List<AdListDTO>());
            }



            return View(result.Data);
        }

        // GET: /Ad/Detail/5
        [AllowAnonymous]
        public IActionResult Detail(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Yanlış elan ID-si";
                return RedirectToAction("Index");
            }

            var result = _adService.GetById(id);

            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("Index");
            }

            return View(result.Data);
        }

        // GET: /Ad/Add
        [Authorize]

        [Authorize]
        public IActionResult Add()
        {
            ViewBag.Categories = _categoryService.GetAll().Data;
            ViewBag.Cities = _cityService.GetAll().Data;
            return View();
        }

        //public IActionResult Add()
        //{
        //    // Kategoriya və şəhər siyahılarını ViewBag və ya ViewData ilə göndərmək
        //    // (Bu məlumatları başqa service-lərdən almalı olacaqsınız)
        //    // ViewBag.Categories = _categoryService.GetAll();
        //    // ViewBag.Cities = _cityService.GetAll();

        //    return View();
        //}

        // POST: /Ad/Add
        //[HttpPost]
        //[Authorize]
        //[ValidateAntiForgeryToken]
        //[HttpPost]
        //[Authorize]
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AdAddDTO dto, List<IFormFile> images)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var ad = new Ad
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                CityId = dto.CityId,
                UserId = GetCurrentUserId()
            };

            _context.Ads.Add(ad);
            _context.SaveChanges(); // ⚠ AdId alınır

            // 🔥 ŞƏKİLLƏRİ YAZ
            if (images != null && images.Any())
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/ads");
                Directory.CreateDirectory(folder);

                foreach (var file in images)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string path = Path.Combine(folder, fileName);

                    using var stream = new FileStream(path, FileMode.Create);
                    file.CopyTo(stream);

                    _context.AdImages.Add(new AdImage
                    {
                        AdId = ad.Id,
                        ImageUrl = fileName   // 🔥 YALNIZ FAYL ADI
                    });
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        // GET: /Ad/Edit/5
        [Authorize]
        [Authorize]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction("Index");

            var ad = _context.Ads
                .Include(a => a.AdImages)
                .FirstOrDefault(a => a.Id == id);

            if (ad == null)
                return NotFound();

            var editDto = new AdUpdateDTO
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,
                CategoryId = ad.CategoryId,
                CityId = ad.CityId
            };

            ViewBag.Categories = _categoryService.GetAll().Data;
            ViewBag.Cities = _cityService.GetAll().Data;

            ViewBag.Images = ad.AdImages
                .Select(i => "/uploads/ads/" + i.ImageUrl)
                .ToList();

            return View(editDto);
        }




        // POST: /Ad/Edit/5
        //[HttpPost]
        //[Authorize]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(int id, AdUpdateDTO dto)
        //{
        //    if (id != dto.Id)
        //    {
        //        TempData["ErrorMessage"] = "Yanlış elan ID-si";
        //        return RedirectToAction("Index");
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        // Kategoriya və şəhər siyahılarını yenidən göndərin
        //        return View(dto);
        //    }

        //    var currentUserId = GetCurrentUserId();
        //    var isAdmin = User.IsInRole("Admin"); // Əgər role-based auth istifadə edirsinizsə

        //    var result = _adService.Update(dto, currentUserId, isAdmin);

        //    if (result.IsSuccess)
        //    {
        //        TempData["SuccessMessage"] = result.Message;
        //        return RedirectToAction("Detail", new { id = dto.Id });
        //    }

        //    TempData["ErrorMessage"] = result.Message;
        //    return View(dto);
        //}

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        
        public IActionResult Edit(AdUpdateDTO dto, List<IFormFile> images)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryService.GetAll().Data;
                ViewBag.Cities = _cityService.GetAll().Data;
                ViewBag.Images = _context.AdImages
                    .Where(x => x.AdId == dto.Id)
                    .Select(i => "/uploads/ads/" + i.ImageUrl)
                    .ToList();

                return View(dto);
            }

            var ad = _context.Ads
                .Include(a => a.AdImages)
                .FirstOrDefault(a => a.Id == dto.Id);

            if (ad == null)
                return NotFound();

            ad.Title = dto.Title;
            ad.Description = dto.Description;
            ad.Price = dto.Price;
            ad.CategoryId = dto.CategoryId;
            ad.CityId = dto.CityId;

            if (images != null && images.Any())
            {
                foreach (var img in ad.AdImages)
                {
                    var path = Path.Combine(_env.WebRootPath, "uploads/ads", img.ImageUrl);
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }

                _context.AdImages.RemoveRange(ad.AdImages);

                foreach (var file in images)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(_env.WebRootPath, "uploads/ads", fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    file.CopyTo(stream);

                    _context.AdImages.Add(new AdImage
                    {
                        AdId = ad.Id,
                        ImageUrl = fileName
                    });
                }
            }

            _context.SaveChanges();
            return RedirectToAction("Detail", new { id = ad.Id });
        }



        // POST: /Ad/Delete/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Yanlış elan ID-si";
                return RedirectToAction("Index");
            }

            var currentUserId = GetCurrentUserId();
            var isAdmin = User.IsInRole("Admin");

            var result = _adService.Delete(id, currentUserId, isAdmin);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: /Ad/MyAds
        [Authorize]
        public IActionResult MyAds()
        {
            var currentUserId = GetCurrentUserId();

            // MyAds üçün xüsusi service metodu əlavə etməlisiniz
            // var result = _adService.GetUserAds(currentUserId);
            // return View(result.Data);

            // Hələlik sadəcə Index-ə yönləndir
            TempData["InfoMessage"] = "Bu səhifə hazırlanma prosesindədir";
            return RedirectToAction("Index");
        }

        // Helper metod - cari istifadəçi ID-sini əldə et
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId))
                return userId;

            return 0;
        }
    }
}