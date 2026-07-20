using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Layout
{
    public class AdminLayoutFooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}