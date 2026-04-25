using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class SearchBoxViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<FilterColumnViewModel> columns)
        {
            return View(columns);
        }
    }
}
