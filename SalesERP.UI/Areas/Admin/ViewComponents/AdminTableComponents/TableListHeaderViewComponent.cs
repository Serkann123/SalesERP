using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableListHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(TableListHeaderViewModel model)
        {
            model.ControllerName = ViewContext.RouteData.Values["controller"]?.ToString();
            model.ActionName = "Create" + model.ControllerName;

            return View(model);
        }
    }
}
