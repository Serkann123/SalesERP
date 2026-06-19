using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents
{
    public class TableListHeaderViewComponent : ViewComponent
    {
        private readonly IAuthorizationService _authorizationService;

        private static readonly Dictionary<string, string> SpecialPolicies = new()
        {
            { "Users", "SuperAdminOnly" },
            { "Roles", "SuperAdminOnly" }
        };

        public TableListHeaderViewComponent(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task<IViewComponentResult> InvokeAsync(TableListHeaderViewModel model)
        {
            model ??= new TableListHeaderViewModel
            {
                FilterColumns = new List<FilterColumnViewModel>()
            };

            var controller = ViewContext.RouteData.Values["controller"]?.ToString();

            model.ControllerName = controller;
            model.ActionName = "Create" + controller;

            var createPolicy = SpecialPolicies.TryGetValue(controller!, out var specialPolicy)
                ? specialPolicy
                : $"{controller}.Create";

            model.CanCreate = (await _authorizationService
                .AuthorizeAsync(UserClaimsPrincipal, createPolicy))
                .Succeeded;

            return View(model);
        }
    }
}