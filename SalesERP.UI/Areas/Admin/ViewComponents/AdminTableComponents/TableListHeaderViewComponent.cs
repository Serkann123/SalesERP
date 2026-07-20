using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Authorization;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Tables;

namespace SalesERP.UI.Areas.Admin.ViewComponents.AdminTableComponents;

public class TableListHeaderViewComponent : ViewComponent
{
    private readonly IAuthorizationService _authorizationService;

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

        var controllerName = ViewContext.RouteData.Values["controller"]?.ToString();

        model.ControllerName = controllerName;
        model.ActionName = string.IsNullOrWhiteSpace(controllerName)
            ? null
            : $"Create{controllerName}";

        var createPermission = GetCreatePermission(controllerName);

        model.CanCreate =
            !string.IsNullOrWhiteSpace(createPermission) &&
            (await _authorizationService.AuthorizeAsync(
                UserClaimsPrincipal,
                createPermission)).Succeeded;

        return View(model);
    }

    private static string? GetCreatePermission(string? controllerName)
    {
        return controllerName?.ToLowerInvariant() switch
        {
            "category" => AppPermissions.Category.Create,
            "product" => AppPermissions.Product.Create,
            "customer" => AppPermissions.Customer.Create,
            "order" => AppPermissions.Order.Create,
            "orderdetail" => AppPermissions.OrderDetail.Create,
            "invoice" => AppPermissions.Invoice.Create,
            "payment" => AppPermissions.Payment.Create,
            "installment" => AppPermissions.Installment.Create,
            "productentry" => AppPermissions.ProductEntry.Create,
            "stockmovement" => AppPermissions.StockMovement.Create,
            "users" => AppPermissions.User.Create,
            "roles" => AppPermissions.Role.Create,
            _ => null
        };
    }
}