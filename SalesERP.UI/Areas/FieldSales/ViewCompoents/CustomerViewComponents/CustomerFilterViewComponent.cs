using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Filters;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.CustomerViewComponents
{
    public class CustomerFilterViewComponent: ViewComponent
    {
        public IViewComponentResult Invoke(FieldSalesCustomerFilterRequestDto req)
        {
            var model = req ?? new FieldSalesCustomerFilterRequestDto();

            return View(model);
        }
    }
}
