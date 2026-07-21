using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.FieldSalesUIViewComponents
{
    [NonViewComponent]
    public class FieldSalesLayoutScriptViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
