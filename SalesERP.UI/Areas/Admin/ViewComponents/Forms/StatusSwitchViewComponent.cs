using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Forms
{
    public class StatusSwitchViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(bool? status = null)
        {
            return View(status ?? true);
        }
    }
}
