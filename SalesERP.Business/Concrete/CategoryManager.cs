using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class CategoryManager : GenericManager<Category>, ICategoryService
    {
        public CategoryManager(ICategoryDal categoryDal) : base(categoryDal)
        {
        }
    }
}
