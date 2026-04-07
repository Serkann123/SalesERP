using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.IdentityDto;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult CreateRegister()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRegister(RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            AppUser user = new AppUser()
            {
                UserName = dto.UserName,
                Name = dto.Name,
                Surname = dto.Surname,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Status = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Manager");
                return RedirectToAction("Index", "Login");
            }

            foreach (var item in result.Errors)
            {
                if (item.Code.Contains("Password"))
                    ModelState.AddModelError("Password", item.Description);
                else if (item.Code.Contains("Email"))
                    ModelState.AddModelError("Email", item.Description);
                else if (item.Code.Contains("UserName"))
                    ModelState.AddModelError("UserName", item.Description);
                else
                    ModelState.AddModelError("", item.Description);
            }

            return View(dto);
        }
    }
}
