using Entities.TableModels.Membership;
using FindoMVC.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

[Area("Admin")]
[AllowAnonymous]
[Authorize(Roles = "Admin")]
public class AccountController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;

    public AccountController(
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public IActionResult Login() => View();

    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            ModelState.AddModelError("", "Admin icazəsi yoxdur");
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            password,
            false,
            false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Email və ya şifrə yanlışdır");
            return View();
        }

        // 🔴 QƏTİ ŞƏKİLDƏ BU OLMALIDIR
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    // GET
    public IActionResult ChangePassword()
    {
        return View();
    }

    // POST
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return RedirectToAction("Login");

        var result = await _userManager.ChangePasswordAsync(
            user,
            vm.CurrentPassword,
            vm.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(vm);
        }

        // 🔐 Security: cookie-ni yenilə
        await _signInManager.RefreshSignInAsync(user);

        ViewBag.Success = "Şifrə uğurla dəyişdirildi";
        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}
