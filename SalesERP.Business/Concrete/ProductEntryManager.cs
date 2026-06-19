using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class ProductEntryManager : GenericManager<ProductEntry>, IProductEntryService
    {
        public ProductEntryManager(IProductEntryDal productEntryDal) : base(productEntryDal)
        {
        }
    }
}
