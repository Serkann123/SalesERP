using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableActionViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int id)
        {

            var controller = ViewContext.RouteData.Values["controller"]?.ToString();

            var model = new TableActionViewModel
            {
                ControllerName = controller,
                DeleteAction = "Delete" + controller,
                UpdateAction = "Update" + controller,
                RouteId = id
            };

            return View(model);
        }
    }
}
