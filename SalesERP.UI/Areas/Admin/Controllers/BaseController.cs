using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Extensions;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected void SetTableHeader(string title, string buttonText, int count, List<FilterColumnViewModel> filters)
        {
            var headerModel = new TableListHeaderViewModel
            {
                Title = title,
                ButtonText = buttonText,
                Count = count,
                FilterColumns = filters
            };
            ViewBag.headerConfing = headerModel;
        }

        protected async Task ApplyApiErrorsAsync(HttpResponseMessage response, string toastMessage)
        {
            await this.AddApiErrorsToModelStateAsync(response);
            this.AddToast(toastMessage, ToastType.Error);
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        protected IActionResult ViewOrPartial<TModel>(string partialViewName, TModel model)
        {
            if (IsAjaxRequest())
            {
                var wrapperModel = new TableWrapperViewModel
                {
                    TableModel = model,
                    TablePartialName = partialViewName
                };

                return PartialView("_GenericTableWrapper", wrapperModel);
            }

            return View(model);
        }
    }
}
