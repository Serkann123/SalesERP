using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.CustomerDto;
using X.PagedList;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents.CustomerViewComponents
{
    [NonViewComponent]
    public class CustomerResultViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke(IPagedList<ResultCustomerDto> model)
        {
            return View(model ?? new StaticPagedList<ResultCustomerDto>(new List<ResultCustomerDto>(), 1, 10, 0));
        }
    }
}
