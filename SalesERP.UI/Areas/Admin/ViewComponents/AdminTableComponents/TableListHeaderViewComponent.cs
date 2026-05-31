using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableListHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(TableListHeaderViewModel model)
        {
            if (model == null)
            {
                model = new TableListHeaderViewModel
                {
                    FilterColumns = new List<FilterColumnViewModel>()
                };
            }

            model.ControllerName = ViewContext.RouteData.Values["controller"]?.ToString();
            model.ActionName = "Create" + model.ControllerName;

            return View(model);
        }
    }
}
