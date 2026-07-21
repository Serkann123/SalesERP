using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.CatalogViewComponents
{
    [NonViewComponent]
    public class CatalogFilterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            GridifyRequest? request,
            IEnumerable<SelectListItem>? categories,
            int? categoryId,
            int? customerId,
            string? customerName)
        {
            ViewBag.Categories = categories;
            ViewBag.CategoryId = categoryId;
            ViewBag.CustomerId = customerId;
            ViewBag.CustomerName = customerName;

            return View(request ?? new GridifyRequest());
        }
    }
}
