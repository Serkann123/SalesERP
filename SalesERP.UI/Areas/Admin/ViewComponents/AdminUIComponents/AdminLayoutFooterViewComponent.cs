using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminUIComponents
{
    public class AdminLayoutFooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}