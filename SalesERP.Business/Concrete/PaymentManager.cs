using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class PaymentManager : GenericManager<Payment>, IPaymentService
    {
        public PaymentManager(IPaymentDal paymentDal) : base(paymentDal)
        {
        }
    }
}
