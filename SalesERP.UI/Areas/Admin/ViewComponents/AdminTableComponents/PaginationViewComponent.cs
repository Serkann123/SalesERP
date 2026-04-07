using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class PaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IPagedList model, int itemCount)
        {
            if (model.TotalItemCount <= 10 || model.PageCount <= 1)
            {
                return Content(string.Empty);
            }

            ViewBag.CurrentPageItemCount=itemCount;

            return View(model);
        }
    }
}
