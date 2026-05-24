using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.FieldSalesUIViewComponents
{
    public class SalesPaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IPagedList model)
        {
            if (model == null || model.TotalItemCount <= 12)
            {
                return Content(string.Empty);
            }

            return View(model);
        }
    }
}