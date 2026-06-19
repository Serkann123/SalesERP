using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class StatusSwitchViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(bool status = false)
        {
            return View(status);
        }
    }
}
