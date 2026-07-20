using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.ViewModels.Filters;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.ViewModels.Tables;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        protected void SetTableHeader(
            string title,
            string buttonText,
            int count,
            List<FilterColumnViewModel> filters)
        {
            ViewBag.HeaderConfig = new TableListHeaderViewModel
            {
                Title = title,
                ButtonText = buttonText,
                Count = count,
                FilterColumns = filters
            };
        }

        protected async Task ApplyApiErrorsAsync(
            HttpResponseMessage response,
            string toastMessage)
        {
            await this.AddApiErrorsToModelStateAsync(response);
            this.AddToast(toastMessage, ToastType.Error);
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        protected async Task<IActionResult> ViewOrPartialAsync<TModel>(
            string partialViewName,
            TModel model)
        {
            var authorizationService = HttpContext.RequestServices
                .GetRequiredService<TableActionAuthorizationService>();

            var controllerName = RouteData.Values["controller"]?.ToString();

            ViewData["ShowActions"] =
                !string.IsNullOrWhiteSpace(controllerName) &&
                await authorizationService.CanShowActionsAsync(
                    User,
                    controllerName);

            if (IsAjaxRequest())
            {
                var wrapperModel = new TableWrapperViewModel
                {
                    TableModel = model,
                    TablePartialName = partialViewName
                };

                return PartialView(
                    "Tables/_GenericTableWrapper",
                    wrapperModel);
            }

            return View(model);
        }

        protected void SetCreateFormConfig(CreateFormConfigViewModel model)
        {
            SetFormConfig(model);
        }

        protected void SetUpdateFormConfig(UpdateFormConfigViewModel model)
        {
            SetFormConfig(model);
        }

        private void SetFormConfig(FormLayoutViewModel config)
        {
            config.ControllerName =
                RouteData.Values["controller"]?.ToString();

            config.FormAction =
                (config.IsUpdate ? "Update" : "Create") +
                config.ControllerName;

            config.ButtonText =
                config.IsUpdate ? "Güncelle" : "Kaydet";

            config.ButtonIcon =
                config.IsUpdate
                    ? "bi bi-arrow-repeat"
                    : "bi bi-check2-circle";

            ViewData["FormConfig"] = config;
        }
    }
}