using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class OrderManager : IOrderService
    {
        private readonly IOrderDal _orderDal;
        public OrderManager(IOrderDal orderDal)
        {
            _orderDal = orderDal;
        }

        IGenericDal<Order> IGenericService<Order>.GenericDal => _orderDal;
        public async Task TCreateAsync(Order entity)
        {
            await _orderDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Order entity)
        {
            await _orderDal.DeleteAsync(entity);
        }

        public async Task<List<Order>> TGetAllAsync()
        {
            return await _orderDal.GetAllAsync();
        }

        public async Task<Order> TGetByIdAsync(int id)
        {
            return await _orderDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Order entity)
        {
            await _orderDal.UpdateAsync(entity);
        }
    }
}
