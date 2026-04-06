using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class PaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IPagedList model)
        {
            if (model.TotalItemCount <= 10 || model.PageCount <= 1)
            {
                return Content(string.Empty);
            }

            return View(model);
        }
    }
}
