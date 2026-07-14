using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Authorization;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin
    .ViewComponents.AdminTableComponents
{
    public class TableActionViewComponent : ViewComponent
    {
        private readonly TableActionAuthorizationService
            _authorizationService;

        public TableActionViewComponent(
            TableActionAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var controller = ViewContext.RouteData
                .Values["controller"]?.ToString();

            if (string.IsNullOrWhiteSpace(controller))
                return View(new TableActionViewModel());

            var canUpdate = await _authorizationService
                .CanAsync(
                    UserClaimsPrincipal,
                    controller,
                    "Update");

            var canDelete = await _authorizationService
                .CanAsync(
                    UserClaimsPrincipal,
                    controller,
                    "Delete");

            var model = new TableActionViewModel
            {
                ControllerName = controller,
                UpdateAction = $"Update{controller}",
                DeleteAction = $"Delete{controller}",
                RouteId = id,
                CanUpdate = canUpdate,
                CanDelete = canDelete
            };

            return View(model);
        }
    }
}