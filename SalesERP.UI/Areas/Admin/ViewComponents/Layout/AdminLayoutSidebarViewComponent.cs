using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Authorization;
using SalesERP.UI.ViewModels.Layout;

namespace SalesERP.UI.Areas.Admin.ViewComponents.Layout;

public class AdminLayoutSidebarViewComponent : ViewComponent
{
    private readonly IAuthorizationService _authorizationService;

    public AdminLayoutSidebarViewComponent(IAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new SidebarViewModel
        {
            CanViewCategories = await CanAsync(AppPermissions.Category.Read),
            CanViewProducts = await CanAsync(AppPermissions.Product.Read),
            CanViewCustomers = await CanAsync(AppPermissions.Customer.Read),
            CanViewOrders = await CanAsync(AppPermissions.Order.Read),
            CanViewOrderDetails = await CanAsync(AppPermissions.OrderDetail.Read),
            CanViewInvoices = await CanAsync(AppPermissions.Invoice.Read),
            CanViewPayments = await CanAsync(AppPermissions.Payment.Read),
            CanViewInstallments = await CanAsync(AppPermissions.Installment.Read),
            CanViewProductEntries = await CanAsync(AppPermissions.ProductEntry.Read),
            CanViewStockMovements = await CanAsync(AppPermissions.StockMovement.Read),
            CanViewUsers = await CanAsync(AppPermissions.User.Read),
            CanViewRoles = await CanAsync(AppPermissions.Role.Read),
            CanAccessFieldSales = await CanAsync(AppPermissions.FieldSales.Access),
            CanManageRestore = await CanAsync(AppPermissions.Restore.Manage)
        };

        return View(model);
    }

    private async Task<bool> CanAsync(string permission)
    {
        var result = await _authorizationService.AuthorizeAsync(UserClaimsPrincipal, permission);
        return result.Succeeded;
    }
}
