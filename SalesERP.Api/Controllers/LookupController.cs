using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LookupController : ControllerBase
{
    private readonly ILookupService _lookupService;
    private readonly IAuthorizationService _authorizationService;

    public LookupController(
        ILookupService lookupService,
        IAuthorizationService authorizationService)
    {
        _lookupService = lookupService;
        _authorizationService = authorizationService;
    }

    [HttpGet("product/categories")]
    public async Task<IActionResult> GetProductCategories(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Product.Create,
            AppPermissions.Product.Update))
            return Forbid();

        var result = await _lookupService
            .GetProductCategoriesAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("order/customers")]
    public async Task<IActionResult> GetOrderCustomers(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Order.Create,
            AppPermissions.Order.Update))
            return Forbid();

        var result = await _lookupService
            .GetOrderCustomersAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("order/users")]
    public async Task<IActionResult> GetOrderUsers(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Order.Create,
            AppPermissions.Order.Update))
            return Forbid();

        var result = await _lookupService
            .GetOrderUsersAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("installment/invoices")]
    public async Task<IActionResult> GetInstallmentInvoices(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Installment.Create,
            AppPermissions.Installment.Update))
            return Forbid();

        var result = await _lookupService
            .GetInstallmentInvoicesAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("payment/invoices")]
    public async Task<IActionResult> GetPaymentInvoices(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Payment.Create,
            AppPermissions.Payment.Update))
            return Forbid();

        var result = await _lookupService
            .GetPaymentInvoicesAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("invoice/orders")]
    public async Task<IActionResult> GetInvoiceOrders(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.Invoice.Create,
            AppPermissions.Invoice.Update))
            return Forbid();

        var result = await _lookupService
            .GetInvoiceOrdersAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("order-detail/orders")]
    public async Task<IActionResult> GetOrderDetailOrders(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.OrderDetail.Create,
            AppPermissions.OrderDetail.Update))
            return Forbid();

        var result = await _lookupService
            .GetOrderDetailOrdersAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("order-detail/products")]
    public async Task<IActionResult> GetOrderDetailProducts(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.OrderDetail.Create,
            AppPermissions.OrderDetail.Update))
            return Forbid();

        var result = await _lookupService
            .GetOrderDetailProductsAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("product-entry/products")]
    public async Task<IActionResult> GetProductEntryProducts(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.ProductEntry.Create,
            AppPermissions.ProductEntry.Update))
            return Forbid();

        var result = await _lookupService
            .GetProductEntryProductsAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("stock-movement/products")]
    public async Task<IActionResult> GetStockMovementProducts(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.StockMovement.Create,
            AppPermissions.StockMovement.Update))
            return Forbid();

        var result = await _lookupService
            .GetStockMovementProductsAsync(cancellationToken);

        return Ok(result);
    }

    [HttpGet("users/roles")]
    public async Task<IActionResult> GetUserRoles(
        CancellationToken cancellationToken)
    {
        if (!await HasAnyPermissionAsync(
            AppPermissions.User.Create,
            AppPermissions.User.Update))
            return Forbid();

        var result = await _lookupService
            .GetUserRolesAsync(cancellationToken);

        return Ok(result);
    }

    private async Task<bool> HasAnyPermissionAsync(
        params string[] permissions)
    {
        if (User.IsInRole("Admin"))
            return true;

        foreach (var permission in permissions)
        {
            var authorizationResult =
                await _authorizationService
                    .AuthorizeAsync(User, permission);

            if (authorizationResult.Succeeded)
                return true;
        }

        return false;
    }
}