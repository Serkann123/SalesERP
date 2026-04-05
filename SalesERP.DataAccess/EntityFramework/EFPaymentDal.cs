using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFPaymentDal : GenericRepository<Payment>, IPaymentDal
    {
        public EFPaymentDal(SalesERPContext context) : base(context)
        {
        }
    }
}
