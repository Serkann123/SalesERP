using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class OrderManager : GenericManager<Order>, IOrderService
    {
        public OrderManager(IOrderDal orderDal) : base(orderDal)
        {
        }
    }
}
