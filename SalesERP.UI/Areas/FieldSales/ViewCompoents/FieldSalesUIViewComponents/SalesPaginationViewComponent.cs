using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.FieldSalesUIViewComponents
{
    public class SalesPaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IPagedList model, int itemCount)
        {
            if (model == null || model.TotalItemCount <= 12)
            {
                return Content(string.Empty);
            }

            ViewBag.CurrentPageItemCount = itemCount;

            return View(model);
        }
    }
}