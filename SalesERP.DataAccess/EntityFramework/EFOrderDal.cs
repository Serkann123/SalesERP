using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFOrderDal : GenericRepository<Order>, IOrderDal
    {
        public EFOrderDal(SalesERPContext context) : base(context)
        {
        }
    }
}
