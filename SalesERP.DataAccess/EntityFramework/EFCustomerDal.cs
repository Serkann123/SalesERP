using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFCustomerDal : GenericRepository<Customer>, ICustomerDal
    {
        public EFCustomerDal(SalesERPContext context) : base(context)
        {
        }
    }
}
