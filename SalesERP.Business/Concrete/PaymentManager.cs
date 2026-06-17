using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class PaymentManager : IPaymentService
    {
        private readonly IPaymentDal _paymentDal;
        public PaymentManager(IPaymentDal paymentDal)
        {
            _paymentDal = paymentDal;
        }

        IGenericDal<Payment> IGenericService<Payment>.GenericDal => _paymentDal;
        public async Task TCreateAsync(Payment entity)
        {
            await _paymentDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Payment entity)
        {
            await _paymentDal.DeleteAsync(entity);
        }

        public async Task<List<Payment>> TGetAllAsync()
        {
            return await _paymentDal.GetAllAsync();
        }

        public async Task<Payment> TGetByIdAsync(int id)
        {
            return await _paymentDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Payment entity)
        {
            await _paymentDal.UpdateAsync(entity);
        }
    }
}
