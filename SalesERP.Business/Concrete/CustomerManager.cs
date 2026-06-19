using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class CustomerManager : GenericManager<Customer>, ICustomerService
    {
        public CustomerManager(ICustomerDal customerDal) : base(customerDal)
        {
        }
    }
}
