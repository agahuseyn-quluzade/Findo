using DAL.Database;
using Entities.TableModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
[Authorize]
public class FavoriteController : Controller
{
    private readonly ApplicationDbContext _context;

    public FavoriteController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ⭐ MY FAVORITES
    public IActionResult Index()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var favorites = _context.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.Ad)
                .ThenInclude(a => a.AdImages)
            .ToList();

        return View(favorites);
    }

    // ➕ ADD
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(int adId)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        bool exists = _context.Favorites
            .Any(f => f.UserId == userId && f.AdId == adId);

        if (!exists)
        {
            _context.Favorites.Add(new Favorite
            {
                UserId = userId,
                AdId = adId
            });

            _context.SaveChanges();
        }

        return Redirect(Request.Headers["Referer"].ToString());
    }

    // ❌ REMOVE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var favorite = _context.Favorites
            .FirstOrDefault(f => f.Id == id && f.UserId == userId);

        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            _context.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}

