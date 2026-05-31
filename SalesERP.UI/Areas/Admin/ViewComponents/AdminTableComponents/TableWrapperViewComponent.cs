using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableWrapperViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(TableWrapperViewModel model)
        {
            return View(model);
        }
    }
}
