using SalesERP.Business.Abstract;
using SalesERP.DTO.LookupDto;

namespace SalesERP.Business.Concrete;

public class LookupManager : ILookupService
{
    private readonly ILookupDal _lookupDal;

    public LookupManager(ILookupDal lookupDal)
    {
        _lookupDal = lookupDal;
    }

    public Task<List<LookupItemDto>> GetProductCategoriesAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetCategoriesAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetOrderCustomersAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetCustomersAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetOrderUsersAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetUsersAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetInstallmentInvoicesAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetInvoicesAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetPaymentInvoicesAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetInvoicesAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetInvoiceOrdersAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetOrdersAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetOrderDetailOrdersAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetOrdersAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetOrderDetailProductsAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetProductsAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetProductEntryProductsAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetProductsAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetStockMovementProductsAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetProductsAsync(cancellationToken);

    public Task<List<LookupItemDto>> GetUserRolesAsync(
        CancellationToken cancellationToken = default)
        => _lookupDal.GetRolesAsync(cancellationToken);
}