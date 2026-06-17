using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class InvoiceManager : IInvoiceService
    {
        private readonly IInvoiceDal _invoiceDal;
        public InvoiceManager(IInvoiceDal invoiceDal)
        {
            _invoiceDal = invoiceDal;
        }
        IGenericDal<Invoice> IGenericService<Invoice>.GenericDal => _invoiceDal;

        public async Task TCreateAsync(Invoice entity)
        {
            await _invoiceDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Invoice entity)
        {
            await _invoiceDal.DeleteAsync(entity);
        }

        public async Task<List<Invoice>> TGetAllAsync()
        {
            return await _invoiceDal.GetAllAsync();
        }

        public async Task<Invoice> TGetByIdAsync(int id)
        {
            return await _invoiceDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Invoice entity)
        {
            await _invoiceDal.UpdateAsync(entity);
        }
    }
}
