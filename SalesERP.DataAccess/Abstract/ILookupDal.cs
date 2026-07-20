using SalesERP.DTO.LookupDto;

namespace SalesERP.Business.Abstract;

public interface ILookupDal
{
    Task<List<LookupItemDto>> GetCategoriesAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetCustomersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetInvoicesAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetOrdersAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetProductsAsync(
        CancellationToken cancellationToken = default);

    Task<List<LookupItemDto>> GetRolesAsync(
        CancellationToken cancellationToken = default);
}