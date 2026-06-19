using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableWrapperViewComponent : ViewComponent
    {
        private readonly TableActionAuthorizationService _tableActionAuthorizationService;

        public TableWrapperViewComponent(TableActionAuthorizationService tableActionAuthorizationService)
        {
            _tableActionAuthorizationService = tableActionAuthorizationService;
        }

        public async Task<IViewComponentResult> InvokeAsync(TableWrapperViewModel model)
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();

            var showActions = false;

            if (!string.IsNullOrWhiteSpace(controller))
            {
                showActions = await _tableActionAuthorizationService
                    .CanShowActionsAsync(UserClaimsPrincipal, controller);
            }

            ViewData["ShowActions"] = showActions;

            return View(model);
        }
    }
}