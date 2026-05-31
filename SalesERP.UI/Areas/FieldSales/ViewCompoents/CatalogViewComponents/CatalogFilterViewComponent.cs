using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Filters;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.CatalogViewComponents
{
    public class CatalogFilterViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke(FieldSalesCatalogFilterRequestDto req)
        {
            var model = req ?? new FieldSalesCatalogFilterRequestDto();
            return View(model);
        }
    }
}
