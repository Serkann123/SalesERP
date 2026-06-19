using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class OrderDetailManager : GenericManager<OrderDetail>, IOrderDetailService
    {
        public OrderDetailManager(IOrderDetailDal orderDetailDal): base(orderDetailDal)
        {
        }
    }
}
