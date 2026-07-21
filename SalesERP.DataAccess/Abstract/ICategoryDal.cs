using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract;

public interface ICategoryDal : IGenericDal<Category>
{
    Task<bool> HasActiveProductsAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<Category?> GetByNameIncludingInactiveAsync(
        string name,
        int? excludedCategoryId = null,
        CancellationToken cancellationToken = default);
}