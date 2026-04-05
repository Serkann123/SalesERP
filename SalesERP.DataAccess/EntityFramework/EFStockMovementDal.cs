using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFStockMovementDal : GenericRepository<StockMovement>, IStockMovementDal
    {
        public EFStockMovementDal(SalesERPContext context) : base(context)
        {
        }
    }
}
