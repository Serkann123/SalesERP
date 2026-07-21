using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract;

public interface ICustomerDal : IGenericDal<Customer>
{
    Task<Customer?> GetByPhoneIncludingInactiveAsync(
        string phone,
        int? excludedCustomerId = null,
        CancellationToken cancellationToken = default);
}