using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.UI.ViewModels.Layout;
using System.Security.Claims;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.FieldSalesUIViewComponents
{
    [NonViewComponent]
    public class FieldSalesLayoutNavbarViewComponent : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;

        public FieldSalesLayoutNavbarViewComponent(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            var role = HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(role))
            {
                role = "Saha Temsilcisi";
            }

            var model = new SidebarUserViewModel();
            if (user != null)
            {
                model.UserName = user.UserName;
                model.Role = role;
                model.ImageUrl = user.ImageUrl;
                model.Name = user.Name;
                model.Surname = user.Surname;
            }

            return View(model);
        }
    }
}
