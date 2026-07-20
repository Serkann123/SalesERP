using SalesERP.UI.Dtos.LookupDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business;

public class LookupService : BaseService, ILookupService
{
    public LookupService(
        IHttpClientFactory httpClientFactory) : base(httpClientFactory)
    {
    }

    public Task<List<LookupItemDto>> GetProductCategoriesAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("product/categories", cancellationToken);

    public Task<List<LookupItemDto>> GetOrderCustomersAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("order/customers", cancellationToken);

    public Task<List<LookupItemDto>> GetOrderUsersAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("order/users", cancellationToken);

    public Task<List<LookupItemDto>> GetInstallmentInvoicesAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("installment/invoices", cancellationToken);

    public Task<List<LookupItemDto>> GetPaymentInvoicesAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("payment/invoices", cancellationToken);

    public Task<List<LookupItemDto>> GetInvoiceOrdersAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("invoice/orders", cancellationToken);

    public Task<List<LookupItemDto>> GetOrderDetailOrdersAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("order-detail/orders", cancellationToken);

    public Task<List<LookupItemDto>> GetOrderDetailProductsAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("order-detail/products", cancellationToken);

    public Task<List<LookupItemDto>> GetProductEntryProductsAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("product-entry/products", cancellationToken);

    public Task<List<LookupItemDto>> GetStockMovementProductsAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("stock-movement/products", cancellationToken);

    public Task<List<LookupItemDto>> GetUserRolesAsync(
        CancellationToken cancellationToken = default)
        => GetAsync("users/roles", cancellationToken);

    private async Task<List<LookupItemDto>> GetAsync(
        string path,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(
            $"{ApiEndpoints.Lookup}/{path}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<LookupItemDto>>(
                cancellationToken: cancellationToken)
            ?? [];
    }
}