using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFInstallmentDal : GenericRepository<Installment>, IInstallmentDal
    {
        public EFInstallmentDal(SalesERPContext context) : base(context)
        {
        }
    }
}
