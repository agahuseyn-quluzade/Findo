using DAL.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var reports = _context.Reports
                .Include(r => r.Ad)
                .Include(r => r.User)
                .OrderByDescending(r => r.Id)
                .ToList();

            return View(reports);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var report = _context.Reports.FirstOrDefault(r => r.Id == id);

            if (report != null)
            {
                _context.Reports.Remove(report);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
