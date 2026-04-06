using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class ToastMessagesViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            if (TempData["ToastMessage"] == null)
                return Content(string.Empty);

            return View();
        }
    }
}
