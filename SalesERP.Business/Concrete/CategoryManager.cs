using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete;

public class CategoryManager : GenericManager<Category>, ICategoryService
{
    private readonly ICategoryDal _categoryDal;

    public CategoryManager(ICategoryDal categoryDal) : base(categoryDal)
    {
        _categoryDal = categoryDal;
    }

    public async Task<bool> TCanDeactivateAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var hasActiveProducts =
            await _categoryDal
                .HasActiveProductsAsync(
                    categoryId,
                    cancellationToken);

        return !hasActiveProducts;
    }

    public async Task<bool> TDeleteIfUnusedAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        var canDeactivate =
            await TCanDeactivateAsync(
                category.CategoryId,
                cancellationToken);

        if (!canDeactivate)
        {
            return false;
        }

        await base.TDeleteAsync(category);

        return true;
    }
}