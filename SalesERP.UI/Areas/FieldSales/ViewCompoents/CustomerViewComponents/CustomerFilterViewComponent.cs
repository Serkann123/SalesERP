using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.CustomerViewComponents
{
    [NonViewComponent]
    public class CustomerFilterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            GridifyRequest? request,
            string? city,
            string? district)
        {
            ViewBag.City = city;
            ViewBag.District = district;

            return View(request ?? new GridifyRequest());
        }
    }
}
