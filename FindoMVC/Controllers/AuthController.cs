using Entities.DataTransferObjects.Auth;
using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FindoMVC.Controllers
{
    [Authorize]
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region  Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            if (ModelState.IsValid)
            {
                AppUser foundedUser = null;


                foundedUser = await _userManager.FindByEmailAsync(dto.Email);


                if (foundedUser == null)
                {
                    ViewBag.Message = "İstifadəçi adınız və ya şifrəniz yanlışdır!";
                    goto end;
                }
                if (await _userManager.IsInRoleAsync(foundedUser, "Admin"))
                {
                    ViewBag.Message = "Admin istifadəçilər admin paneldən daxil olmalıdır";
                    return View();
                }
                var signInResult = await _signInManager.PasswordSignInAsync(foundedUser, dto.Password, true, true);

                if (!signInResult.Succeeded)
                {
                    ViewBag.Message = "İstifadəçi adınız və ya şifrəniz yanlışdır!";
                    goto end;
                }
            }
            var callbackUrl = Request.Query["ReturnUrl"];

            if (!string.IsNullOrWhiteSpace(callbackUrl))
            {
                return Redirect(callbackUrl);
            }

            return RedirectToAction("Index", "Profile");
        end:
            return View();
        }


        #endregion



        #region   Register
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(dto);
            }

            // 🔴 ƏSAS HƏLL BURADIR
            await _signInManager.SignInAsync(user, isPersistent: true);

            return RedirectToAction("Index", "Profile");
        }

        #endregion


        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Auth");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
