using SalesERP.DTO.LookupDto;

namespace SalesERP.Business.Abstract;

public interface ILookupService
{
    Task<List<LookupItemDto>> GetProductCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetOrderCustomersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetOrderUsersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetInstallmentInvoicesAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetPaymentInvoicesAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetInvoiceOrdersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetOrderDetailOrdersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetOrderDetailProductsAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetProductEntryProductsAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetStockMovementProductsAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetUserRolesAsync(
        CancellationToken cancellationToken = default);
}