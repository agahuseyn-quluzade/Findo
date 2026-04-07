namespace FindoMVC.Areas.Admin.ViewComponent
{
    using DAL.Database;
    using global::FindoMVC.Areas.Admin.Models;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    namespace FindoMVC.Areas.Admin.ViewComponents
    {
        // ⚠️ Ad çox vacibdir:
        // AdminHeaderViewComponent → çağırılarkən "AdminHeader"
        public class AdminHeaderViewComponent : ViewComponent
        {
            private readonly ApplicationDbContext _context;

            public AdminHeaderViewComponent(ApplicationDbContext context)
            {
                _context = context;
            }

            // ⚠️ ViewComponent-də Action YOXDUR
            // Onun yerinə Invoke() var
            public IViewComponentResult Invoke()
            {
                // Login olan admin-in ID-si
                int userId = int.Parse(
                    HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                );

                var user = _context.Users.First(u => u.Id == userId);

                var model = new AdminHeaderVM
                {
                    FullName = user.FullName,
                    ProfileImage = string.IsNullOrEmpty(user.ProfileImage)
                        ? "/admin/img/default-profile.png"
                        : "/uploads/profile/" + user.ProfileImage,
                    PendingAdsCount = _context.Ads.Count(a =>
                        a.IsApproved == false &&
                        a.IsActive == false &&
                        a.Deleted == 0)
                };

                // ⚠️ Bu avtomatik olaraq Default.cshtml-i tapır
                return View(model);
            }
        }
    }

}
