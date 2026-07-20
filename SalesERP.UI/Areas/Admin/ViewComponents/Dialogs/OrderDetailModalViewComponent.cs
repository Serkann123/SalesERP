using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Dialogs
{
    public class OrderDetailModalViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
