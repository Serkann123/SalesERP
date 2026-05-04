using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.UI.ViewModel;
using System.Security.Claims;
namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminUIComponents
{
    public class AdminLayoutSidebarViewComponent : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;

        public AdminLayoutSidebarViewComponent(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

            var model = new SidebarUserViewModel
            {
                UserName = user.UserName,
                Role = role,
                ImageUrl = user.ImageUrl,
                Name = user.Name,
                Surname = user.Surname
            };
            return View(model);
        }
    }
}
