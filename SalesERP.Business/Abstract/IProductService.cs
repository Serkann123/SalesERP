using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface IProductService : IGenericService<Product>
    {
        Task<List<Product>> TGetProductsWithCategoryAsync();
    }
}
