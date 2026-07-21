using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract;

public interface ICategoryService : IGenericService<Category>
{
    Task<bool> TCanDeactivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task<bool> TDeleteIfUnusedAsync(
        Category category,
        CancellationToken cancellationToken = default);
}