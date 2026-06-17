using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class ProductEntryManager : IProductEntryService
    {
        private readonly IProductEntryDal _productEntryDal;
        public ProductEntryManager(IProductEntryDal productEntryDal)
        {
            _productEntryDal = productEntryDal;
        }

        IGenericDal<ProductEntry> IGenericService<ProductEntry>.GenericDal => _productEntryDal;
        public async Task TCreateAsync(ProductEntry entity)
        {
            await _productEntryDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(ProductEntry entity)
        {
            await _productEntryDal.DeleteAsync(entity);
        }

        public async Task<List<ProductEntry>> TGetAllAsync()
        {
            return await _productEntryDal.GetAllAsync();
        }

        public async Task<ProductEntry> TGetByIdAsync(int id)
        {
            return await _productEntryDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(ProductEntry entity)
        {
            await _productEntryDal.UpdateAsync(entity);
        }
    }
}
