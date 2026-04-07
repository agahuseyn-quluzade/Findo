using DAL.Database;
using Entities.DataTransferObjects.Report;
using Entities.TableModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class ReportController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportController(ApplicationDbContext context)
    {
        _context = context;
    }

    // POST: Report/Add
    [HttpPost]
    public IActionResult Add(ReportAddDTO dto)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        Report report = new Report
        {
            Reason = dto.Reason,
            AdId = dto.AdId,
            UserId = userId
        };

        _context.Reports.Add(report);
        _context.SaveChanges();

        return RedirectToAction("Detail", "Ad", new { id = dto.AdId });
    }
}
