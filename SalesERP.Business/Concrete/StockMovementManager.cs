using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class StockMovementManager : GenericManager<StockMovement>, IStockMovementService
    {
        public StockMovementManager(IStockMovementDal stockMovementDal) : base(stockMovementDal)
        {
        }
    }
}
