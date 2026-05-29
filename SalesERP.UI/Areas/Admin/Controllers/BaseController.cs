using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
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

        protected void SetFormConfig(FormLayoutViewModel config)
        {
            // O an çalışan controller adını otomatik alıp nesneye basıyoruz
            config.ControllerName = RouteData.Values["controller"]?.ToString();

            // Form etiketini hangi actioına göre oluşturacağımızı belirleyelim
            config.FormAction = (config.IsUpdate ? "Update" : "Create") + config.ControllerName;

            // İşlem tipine göre buton metni ve ikonlar otomatik tamamlansın
            config.ButtonText = config.IsUpdate ? "Güncelle" : "Kaydet";
            config.ButtonIcon = config.IsUpdate ? "bi bi-arrow-repeat" : "bi bi-check2-circle";
           
            ViewData["FormConfig"] = config;
        }
    }
}
