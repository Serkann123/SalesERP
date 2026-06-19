using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableActionViewComponent : ViewComponent
    {
        private readonly IAuthorizationService _authorizationService;

        private static readonly Dictionary<string, string> SpecialPolicies = new()
        {
            { "Users", "SuperAdminOnly" },
            { "Roles", "SuperAdminOnly" }
        };

        public TableActionViewComponent(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();

            var updatePolicy = SpecialPolicies.TryGetValue(controller!, out var specialPolicy)
                ? specialPolicy
                : $"{controller}.Update";

            var canUpdate = (await _authorizationService
                .AuthorizeAsync(UserClaimsPrincipal, updatePolicy))
                .Succeeded;

            var canDelete = (await _authorizationService
                .AuthorizeAsync(UserClaimsPrincipal, "OnlyAdmin"))
                .Succeeded;

            var model = new TableActionViewModel
            {
                ControllerName = controller,
                DeleteAction = "Delete" + controller,
                UpdateAction = "Update" + controller,
                RouteId = id,
                CanUpdate = canUpdate,
                CanDelete = canDelete
            };

            return View(model);
        }
    }
}