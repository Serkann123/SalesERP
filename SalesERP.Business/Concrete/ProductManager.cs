using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class ProductManager : IProductService
    {
        private readonly IProductDal _productDal;
        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }
        IGenericDal<Product> IGenericService<Product>.GenericDal => _productDal;

        public async Task TCreateAsync(Product entity)
        {
            await _productDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Product entity)
        {
            await _productDal.DeleteAsync(entity);
        }

        public async Task<List<Product>> TGetAllAsync()
        {
            return await _productDal.GetAllAsync();
        }

        public async Task<Product> TGetByIdAsync(int id)
        {
            return await _productDal.GetByIdAsync(id);
        }

        public IQueryable<Product> TGetProductsQueryWithCategory()
        {
            return _productDal.GetProductsQueryWithCategory();
        }

        public async Task TUpdateAsync(Product entity)
        {
            await _productDal.UpdateAsync(entity);
        }
    }
}
