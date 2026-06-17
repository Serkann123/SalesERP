using SalesERP.Business.Abstract;
using SalesERP.DataAccess.EntityFramework;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class CustomerManager : ICustomerService
    {
        private readonly ICustomerDal _customerDal;
        public CustomerManager(ICustomerDal customerDal)
        {
            _customerDal = customerDal;
        }

        IGenericDal<Customer> IGenericService<Customer>.GenericDal => _customerDal;

        public async Task TCreateAsync(Customer entity)
        {
            await _customerDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Customer entity)
        {
            await _customerDal.DeleteAsync(entity);
        }

        public async Task<List<Customer>> TGetAllAsync()
        {
            return await _customerDal.GetAllAsync();
        }

        public async Task<Customer> TGetByIdAsync(int id)
        {
            return await _customerDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Customer entity)
        {
            await _customerDal.UpdateAsync(entity);
        }
    }
}
