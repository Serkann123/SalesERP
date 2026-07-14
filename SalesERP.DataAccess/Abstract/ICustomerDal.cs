using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface ICustomerDal : IGenericDal<Customer>
    {
        Task<bool> ExistsByPhoneAsync(string phone, int? excludedCustomerId = null);
    }
}
