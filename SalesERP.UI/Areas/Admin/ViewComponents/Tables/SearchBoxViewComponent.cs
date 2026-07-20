using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModels.Filters;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Tables
{
    public class SearchBoxViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(List<FilterColumnViewModel> columns)
        {
            return View(columns);
        }
    }
}
