using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.IdentityDto;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public LoginController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            var result = await _signInManager.PasswordSignInAsync(
                loginDto.UserName, loginDto.Password, loginDto.RememberMe, false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(loginDto.UserName);

                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Index", "Category", new { area = "Admin" });
                    }

                    if (await _userManager.IsInRoleAsync(user, "SalesRepresentative"))
                    {
                        return RedirectToAction("Index", "Customer", new { area = "FieldSales" });
                    }
                }
            }

            ModelState.AddModelError("", "Geçersiz Email veya şifre.");
            return View(loginDto);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Login", new { area = "Admin" });
        }
    }
}
