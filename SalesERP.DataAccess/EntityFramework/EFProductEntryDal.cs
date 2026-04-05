using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFProductEntryDal : GenericRepository<ProductEntry>, IProductEntryDal
    {
        public EFProductEntryDal(SalesERPContext context) : base(context)
        {
        }
    }
}
