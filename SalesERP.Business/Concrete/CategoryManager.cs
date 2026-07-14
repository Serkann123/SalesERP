using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class CategoryManager : GenericManager<Category>, ICategoryService
    {
        private readonly ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
            : base(categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public async Task<bool> TDeleteIfUnusedAsync(Category category)
        {
            var hasActiveProducts = await _categoryDal.HasProductsAsync(category.CategoryId);

            if (hasActiveProducts)
            {
                return false;
            }

            await base.TDeleteAsync(category);

            return true;
        }
    }
}