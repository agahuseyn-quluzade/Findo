using BLL.Abstract;
using DAL.Database;
using Entities.DataTransferObjects.Ad;
using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FindoMVC.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {          
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =======================
        // PROFILE MAIN
        // =======================
        public IActionResult Index()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var user = _context.Users
                .FirstOrDefault(u => u.Id == userId);

            return View(user);
        }

        // =======================
        // MY ADS
        // =======================
        public IActionResult MyAds()
        {
            var user = GetCurrentUser();

            var ads = _context.Ads
               
                 .Where(a =>
                        a.UserId == user.Id &&
                        a.Deleted == 0 &&
                        a.IsApproved == true)
                .Include(a => a.AdImages)
                .Include(a => a.Category)
                .Select(a => new AdListDTO
                {
                    Id = a.Id,
                    Title = a.Title,
                    Price = a.Price,
                    CategoryName = a.Category.Name,
                    ImageUrl = a.AdImages.Any()
                        ? "/uploads/ads/" + a.AdImages.First().ImageUrl
                        : "/uploads/ads/no-image.jpg"
                })
                .ToList();

            ViewBag.ProfileUser = user;   // 🔥 BU VACİB
            return View(ads);
        }




        // =======================
        // FAVORITE ADS
        // =======================
        [Authorize]
        public IActionResult FavoriteAds()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.ProfileUser = _context.Users.First(u => u.Id == userId);
            var ads = _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Ad)
                    .ThenInclude(a => a.AdImages)
                .Include(f => f.Ad.Category)
                .Select(f => new AdListDTO
                {
                    Id = f.Ad.Id,
                    Title = f.Ad.Title,
                    Price = f.Ad.Price,
                    CategoryName = f.Ad.Category != null ? f.Ad.Category.Name : "",
                    ImageUrl = f.Ad.AdImages.Any()
                        ? "/uploads/ads/" + f.Ad.AdImages.First().ImageUrl
                        : "/uploads/ads/no-image.jpg"
                })
                .ToList();

            return View(ads);
        }



        // =======================
        // ARCHIVED ADS
        // (əgər IsArchived YOXDURSA,
        // bu metod sadəcə boş siyahı qaytaracaq)
        // =======================
        public IActionResult ArchivedAds()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.ProfileUser = _context.Users.First(u => u.Id == userId);

            var ads = _context.Ads

                .Where(a =>
    a.UserId == userId &&          // 🔥 BUNU YOX İDİ
    a.IsApproved == false &&
    a.IsActive == false &&
    a.Deleted == 0)

                .Include(a => a.AdImages)
                .Include(a => a.Category)
                .Select(a => new AdListDTO
                {
                    Id = a.Id,
                    Title = a.Title,
                    Price = a.Price,
                    CategoryName = a.Category != null ? a.Category.Name : "",
                    ImageUrl = a.AdImages.Any()
                        ? "/uploads/ads/" + a.AdImages.First().ImageUrl
                        : "/uploads/ads/no-image.jpg"
                })
                .ToList();

            return View(ads);
        }


        // =======================
        // PENDING ADS
        // (status sistemi gələndə
        // avtomatik ayrılacaq)
        // =======================
        [Authorize]
        public IActionResult PendingAds()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.ProfileUser = _context.Users.First(u => u.Id == userId);
            var ads = _context.Ads
                .Where(a =>
    a.UserId == userId &&
    a.IsApproved == false &&
    a.IsActive == false &&
    a.Deleted == 0)

                .Include(a => a.AdImages)
                .Include(a => a.Category)
                .Select(a => new AdListDTO
                {
                    Id = a.Id,
                    Title = a.Title,
                    Price = a.Price,
                    CategoryName = a.Category != null ? a.Category.Name : "",
                    ImageUrl = a.AdImages.Any()
                        ? "/uploads/ads/" + a.AdImages.First().ImageUrl
                        : "/uploads/ads/no-image.jpg"
                })
                .ToList();

            return View(ads);
        }



        // =======================
        // EDIT PROFILE
        // =======================
        [Authorize]
        public IActionResult EditProfile()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(AppUser model, IFormFile? profileImage)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            // TEXT FIELDS
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.UserName = model.Email; // ⚠️ Identity üçün vacib
            user.PhoneNumber = model.PhoneNumber;
            user.City = model.City;

            // IMAGE UPLOAD
            if (profileImage != null && profileImage.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/profile");
                Directory.CreateDirectory(folder);

                string fileName = $"profile-{user.Id}{Path.GetExtension(profileImage.FileName)}";
                string path = Path.Combine(folder, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                profileImage.CopyTo(stream);

                user.ProfileImage = fileName;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));


        }
        private AppUser GetCurrentUser()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return _context.Users.FirstOrDefault(u => u.Id == userId);
        }
    }
}
