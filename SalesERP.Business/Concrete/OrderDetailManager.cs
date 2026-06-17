using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class OrderDetailManager : IOrderDetailService
    {
        private readonly IOrderDetailDal _orderDetailDal;
        public OrderDetailManager(IOrderDetailDal orderDetailDal)
        {
            _orderDetailDal = orderDetailDal;
        }

        IGenericDal<OrderDetail> IGenericService<OrderDetail>.GenericDal => _orderDetailDal;
        public async Task TCreateAsync(OrderDetail entity)
        {
            await _orderDetailDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(OrderDetail entity)
        {
            await _orderDetailDal.DeleteAsync(entity);
        }

        public async Task<List<OrderDetail>> TGetAllAsync()
        {
            return await _orderDetailDal.GetAllAsync();
        }

        public async Task<OrderDetail> TGetByIdAsync(int id)
        {
            return await _orderDetailDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(OrderDetail entity)
        {
            await _orderDetailDal.UpdateAsync(entity);
        }
    }
}
