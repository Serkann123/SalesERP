using Microsoft.AspNetCore.Mvc;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    public class FieldSalesBaseController : Controller
    {
        protected bool IsAjaxRequest()
            => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        protected IActionResult ViewOrPartial<TModel>(string partialViewName, TModel model)
        {
            if (IsAjaxRequest())
                return PartialView(partialViewName, model);

            return View(model);
        }
    }
}
