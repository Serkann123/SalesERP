using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.FieldSalesUIViewComponents
{
    [NonViewComponent]
    public class FieldSalesLayoutHeadViewComponent :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
