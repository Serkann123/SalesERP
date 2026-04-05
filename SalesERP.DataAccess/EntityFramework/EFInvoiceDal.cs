using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFInvoiceDal : GenericRepository<Invoice>, IInvoiceDal
    {
        public EFInvoiceDal(SalesERPContext context) : base(context)
        {
        }
    }
}
