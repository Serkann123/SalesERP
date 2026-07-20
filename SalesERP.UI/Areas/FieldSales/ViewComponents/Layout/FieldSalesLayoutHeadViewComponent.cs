using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.FieldSales.ViewComponents.Layout
{
    public class FieldSalesLayoutHeadViewComponent :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
