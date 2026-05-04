using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface IProductDal : IGenericDal<Product>
    {
        Task<List<Product>> GetProductsWithCategoryAsync();
    }
}
